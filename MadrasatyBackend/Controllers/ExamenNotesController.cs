using AutoMapper;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Application.Common.Queries;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Enums;

using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using WebAPI.Controllers;

namespace MadrasatyBackend.Controllers
{
    public class ExamenNotesController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public ExamenNotesController(IApplicationDbContext context, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _context = context;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        [Route("")]
        public async Task<ActionResult> PostExamenNote(ExamenNote model, CancellationToken cancellationToken)
        {
            try
            {
                // 1. Vérifier si le Student existe ET est de type Student
                var student = await _context.Members
                                    .FirstOrDefaultAsync(m => m.Id == model.StudentId && m.Type == UserType.Student, cancellationToken);

                if (student == null)
                {
                    return BadRequest(new { error = $"Student with Id={model.StudentId} does not exist or is not a Student type." });
                }

                // 2. (Optionnel) Vérifier que l'Examen existe aussi
                var examen = await _context.Examens.FindAsync(new object[] { model.ExamenId }, cancellationToken);
                if (examen == null)
                {
                    return BadRequest(new { error = $"Examen with Id={model.ExamenId} does not exist." });
                }

                // 3. Ajouter la note
                _context.ExamenNotes.Add(model);
                await _context.SaveChangesAsync(cancellationToken);

                return Ok(model);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = ex.Message,
                    innerException = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }



        [HttpPut]
        [Route("{examenId:int}/{studentId:int}")]
        public async Task<ActionResult> PutExamenNote(int examenId, int studentId, ExamenNote model, CancellationToken cancellationToken)
        {
            var existingNote = await _unitOfWork.ExamenNotes.GetByKeyAsync(x => x.ExamenId == examenId && x.StudentId == studentId);

            if (existingNote == null)
            {
                throw new NotFoundException(nameof(ExamenNote), $"ExamenId={examenId}, StudentId={studentId}");
            }

            existingNote.Note = model.Note;
            _context.ExamenNotes.Update(existingNote);
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(existingNote);
        }
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetAllExamenNotes(CancellationToken cancellationToken)
        {
            var allNotes = await _context.ExamenNotes
                                          .Include(x => x.Student)
                                          .ToListAsync(cancellationToken);

            // ⚠️ Optionnel mais recommandé : mapper vers un DTO pour éviter l'exposition des propriétés inutiles ou navigation loops
            var result = allNotes.Select(x => new
            {
                x.Id,
                x.Note,
                x.ExamenId,
                Student = new
                {
                    x.Student.Id,
                    x.Student.FirstName,
                    x.Student.LastName,
                    x.Student.Login
                }
            });

            return Ok(result);
        }








        [HttpDelete]
        [Route("{examenId:int}/{studentId:int}")]
        public async Task<ActionResult> DeleteExamenNote(int examenId, int studentId, CancellationToken cancellationToken)
        {
            var existingNote = await _unitOfWork.ExamenNotes.GetByKeyAsync(x => x.ExamenId == examenId && x.StudentId == studentId);

            if (existingNote == null)
            {
                throw new NotFoundException(nameof(ExamenNote), $"ExamenId={examenId}, StudentId={studentId}");
            }

            _context.ExamenNotes.Remove(existingNote);
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(existingNote);
        }


        [HttpGet]
        [Route("by-student/{studentId:int}")]
        public async Task<IActionResult> GetExamenNotesByStudentId(int studentId, CancellationToken cancellationToken)
        {
            var notes = await _context.ExamenNotes
                                       .Include(x => x.Student)
                                       .Where(x => x.StudentId == studentId)
                                       .ToListAsync(cancellationToken);

            if (notes == null || !notes.Any())
            {
                return NotFound($"Aucune note trouvée pour l'étudiant avec l'ID {studentId}.");
            }

            return Ok(notes);
        }

    }
}
