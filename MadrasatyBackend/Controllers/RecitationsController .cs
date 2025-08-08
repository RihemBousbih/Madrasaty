using AutoMapper;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Enums;
using MadrasatyBackend.Infrastructure.UnitOfWorks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using WebAPI.Controllers;



namespace MadrasatyBackend.Controllers
{
    public class RecitationsController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public RecitationsController(IApplicationDbContext context, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _context = context;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        // GET: api/Recitations/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Recitation>> GetRecitationById(int id, CancellationToken cancellationToken)
        {
            var recitation = await _unitOfWork.Recitations.GetByIdAsync(id);
            if (recitation == null)
                return NotFound();

            return Ok(_mapper.Map<Recitation>(recitation));
        }

        // GET: api/Recitations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Recitation>>> GetAllRecitations(CancellationToken cancellationToken)
        {
            var recitations = await _unitOfWork.Recitations.GetAllAsync();
            if (recitations == null || !recitations.Any())
                return NotFound("Aucune récitation trouvée.");

            return Ok(recitations);
        }

        // POST: api/Recitations
        [HttpPost]
        public async Task<IActionResult> CreateRecitation([FromBody] Recitation recitation, CancellationToken cancellationToken)
        {
            // Récupérer le Member correspondant au studentId
            var student = await _context.Members.FindAsync(new object[] { recitation.StudentId }, cancellationToken);
            if (student == null)
            {
                return NotFound($"Student with Id {recitation.StudentId} not found.");
            }

            recitation.Student = student;

            // Même chose pour la séance, si besoin
            var seance = await _context.Seances.FindAsync(new object[] { recitation.SeanceId }, cancellationToken);
            if (seance == null)
            {
                return NotFound($"Seance with Id {recitation.SeanceId} not found.");
            }
            recitation.Seance = seance;

            _context.Recitations.Add(recitation);
            await _context.SaveChangesAsync(cancellationToken);

            return CreatedAtAction(nameof(GetRecitationById), new { id = recitation.Id }, recitation);
        }


        // PUT: api/Recitations/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutRecitation(int id, [FromBody] Recitation recitation, CancellationToken cancellationToken)
        {
            if (id != recitation.Id)
                return BadRequest("ID mismatch between URL and body.");

            var existingRecitation = await _unitOfWork.Recitations.GetByIdAsync(id);
            if (existingRecitation == null)
                return NotFound();

            // Valide Student si modifié
            if (recitation.StudentId != existingRecitation.StudentId)
            {
                var student = await _context.Members.FindAsync(recitation.StudentId);
                if (student == null)
                    return BadRequest("Étudiant introuvable.");
            }

            // Valide Seance si modifié
            if (recitation.SeanceId != existingRecitation.SeanceId)
            {
                var seance = await _context.Seances.FindAsync(recitation.SeanceId);
                if (seance == null)
                    return BadRequest("Séance introuvable.");
            }

            // Mise à jour explicite des champs
            existingRecitation.StudentId = recitation.StudentId;
            existingRecitation.SeanceId = recitation.SeanceId;
            existingRecitation.VerseStart = recitation.VerseStart;
            existingRecitation.VerseEnd = recitation.VerseEnd;
            existingRecitation.Rating = recitation.Rating;
            existingRecitation.Remarques = recitation.Remarques ?? existingRecitation.Remarques;
            existingRecitation.Date = recitation.Date;
            existingRecitation.Errors = recitation.Errors ?? existingRecitation.Errors;

            _context.Recitations.Update(existingRecitation);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        // DELETE: api/Recitations/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRecitation(int id, CancellationToken cancellationToken)
        {
            var recitation = await _unitOfWork.Recitations.GetByIdAsync(id);
            if (recitation == null)
                return NotFound($"La récitation avec l'ID {id} est introuvable.");

            _context.Recitations.Remove(recitation);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
    }
}