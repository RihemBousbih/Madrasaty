using AutoMapper;
using Azure.Core;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Application.Common.Queries;
using MadrasatyBackend.Domain.Constants;
using MadrasatyBackend.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using System.Threading;
using WebAPI.Controllers;

namespace MadrasatyBackend.Controllers
{
    public class ClassroomsController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _UnitOfWork ;


        public ClassroomsController(IApplicationDbContext context, IMapper mapper, IUnitOfWork UnitOfWork)
        {
            _mapper = mapper;
            _context = context;
            _UnitOfWork = UnitOfWork; 
        }

        [HttpPost]
        [Route("")]
        public async Task<ActionResult<int>> PostClassroom([FromBody] Classroom model, CancellationToken cancellationToken)
        {
            try
            {
                // ✅ Vérifier que le SchoolId existe avant insertion
                var school = await _context.Schools.FindAsync(new object[] { model.SchoolId }, cancellationToken);
                if (school == null)
                {
                    return BadRequest($"L'école avec l'ID {model.SchoolId} n'existe pas.");
                }

                // ✅ Inutile de mapper si le modèle est déjà un Classroom
                var entity = model;

                // ✅ Ajout de l'entité
                _context.Classrooms.Add(entity);
                await _context.SaveChangesAsync(cancellationToken);

                // ✅ Retourne l'ID créé avec code 201 Created
                return CreatedAtAction(nameof(GetClassroom), new { id = entity.Id }, entity.Id);
            }
            catch (Exception ex)
            {
                // ✅ Log complet dans la console pour analyse
                Console.WriteLine(ex.ToString());

                // ✅ Retourne l'erreur en détail pour debug
                return Problem(
                    detail: ex.InnerException?.Message ?? ex.Message,
                    title: "Erreur lors de l'ajout d'une salle de classe"
                );
            }
        }

        [HttpGet("ClassroomId")]
        public async Task<ActionResult<Classroom>> GetClassroom(int id, CancellationToken cancellationToken)
        {
            var classroom = await _UnitOfWork.Classrooms.GetByIdAsync(id);
            if (classroom == null)
            {
                throw new NotFoundException(nameof(classroom), id);
            }

            return Ok(_mapper.Map<Classroom>(classroom));
        }


        [HttpGet("all")]
        public async Task<IActionResult> GetAllClassrooms()
        {
            var classrooms = await _context.Classrooms.ToListAsync();
            var result = _mapper.Map<List<Classroom>>(classrooms);
            return Ok(result);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutClassroom(int id, [FromBody] Classroom classroom, CancellationToken cancellationToken)
        {
            if (classroom == null)
                return BadRequest("Le corps de la requête est vide");

            var existingClassroom = await _UnitOfWork.Classrooms.GetByIdAsync(id);
            if (existingClassroom == null)
                return NotFound($"La salle de classe avec l'ID {id} n'a pas été trouvée.");

            var schoolExists = await _UnitOfWork.Schools.GetByIdAsync(classroom.SchoolId);
            if (schoolExists == null)
                return BadRequest($"L'école avec l'ID {classroom.SchoolId} n'existe pas.");

            existingClassroom.Name = classroom.Name;
            existingClassroom.NumberProjector = classroom.NumberProjector;
            existingClassroom.NumberDesk = classroom.NumberDesk;
            existingClassroom.NumberChair = classroom.NumberChair;
            existingClassroom.SchoolId = classroom.SchoolId;

            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteClassroom(int id, CancellationToken cancellationToken)
        {
            var classroom = await _UnitOfWork.Classrooms.GetByIdAsync(id);
            if (classroom == null)
                return NotFound($"La salle de classe avec l'ID {id} n'existe pas.");

            _context.Classrooms.Remove(classroom);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent(); // 204
        }







    }
}
