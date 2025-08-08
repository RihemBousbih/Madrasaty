using AutoMapper;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Application.Common.Queries;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using WebAPI.Controllers;

namespace MadrasatyBackend.Controllers
{
    public class CoursesController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _UnitOfWork;


        public CoursesController(IApplicationDbContext context, IMapper mapper, IUnitOfWork UnitOfWork)
        {
            _mapper = mapper;
            _context = context;
            _UnitOfWork = UnitOfWork;
        }

        


        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetCourse(int id, CancellationToken cancellationToken)
        {
            var course = await _UnitOfWork.Courses.GetByIdAsync(id);
            if (course == null)
                return NotFound();

            return Ok(_mapper.Map<Course>(course));
        }

        [HttpPost]
        public async Task<ActionResult<Course>> PostCourse(Course model, CancellationToken cancellationToken)
        {
            // Vérifier que le supervisor est un Teacher valide
            var supervisor = await _context.Members.FindAsync(model.TeacherId);
            if (supervisor == null || supervisor.Type != UserType.Teacher)
            {
                return BadRequest("Le supervisor spécifié doit être un enseignant valide.");
            }

            try
            {
                await _UnitOfWork.Courses.CreateAsync(model);
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur interne: {ex.Message} | {ex.InnerException?.Message}");
            }


            return CreatedAtAction(nameof(GetCourse), new { id = model.Id }, model);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutCourse(int id, Course course, CancellationToken cancellationToken)
        {
            var existingCourse = await _UnitOfWork.Courses.GetByIdAsync(id);
            if (existingCourse == null)
                return NotFound();

            var supervisor = await _context.Members.FindAsync(course.TeacherId);
            if (supervisor == null || supervisor.Type != UserType.Teacher)
            {
                return BadRequest("Le supervisor spécifié doit être un enseignant valide.");
            }

            // Vérifier que la discipline existe si nécessaire
            var discipline = await _context.Disciplines.FindAsync(course.DisciplineId);
            if (discipline == null)
            {
                return BadRequest("La discipline spécifiée est introuvable.");
            }

            // ✅ Mise à jour explicite uniquement des champs autorisés
            existingCourse.TeacherId = course.TeacherId;
            existingCourse.DisciplineId = course.DisciplineId;

            if (!string.IsNullOrWhiteSpace(course.Name))
            {
                existingCourse.Name = course.Name;
            }

            // ✅ Facultatif selon ton besoin :
            existingCourse.Level = course.Level;
            existingCourse.Coefficient = course.Coefficient;
            existingCourse.Active = course.Active;

            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }



        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCourse(int id, CancellationToken cancellationToken)
        {
            var course = await _UnitOfWork.Courses.GetByIdAsync(id);
            if (course == null)
            {
                return NotFound($"Le cours avec l'ID {id} est introuvable.");
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetAllCourses(CancellationToken cancellationToken)
        {
            var courses = await _UnitOfWork.Courses.GetAllAsync();

            if (courses == null || !courses.Any())
                return NotFound("Aucun cours trouvé.");

            return Ok(courses);
        }






    }
}