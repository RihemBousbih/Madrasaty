using AutoMapper;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers;

namespace MadrasatyBackend.Controllers
{
    public class ExamensController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public ExamensController(IApplicationDbContext context, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _context = context;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Examen>> GetExamen(int id, CancellationToken cancellationToken)
        {
            var examen = await _unitOfWork.Examens.GetByIdAsync(id);
            if (examen == null)
                return NotFound();

            return Ok(_mapper.Map<Examen>(examen));
        }

        [HttpPost]
        public async Task<ActionResult<Examen>> PostExamen(Examen model, CancellationToken cancellationToken)
        {
            if (model.TeacherId == null)
            {
                return BadRequest("TeacherId is required.");
            }

            var teacherMember = await _context.Members.FindAsync(new object[] { model.TeacherId }, cancellationToken);
            if (teacherMember == null)
            {
                return BadRequest($"No member found with id {model.TeacherId}.");
            }

            if (teacherMember.Type != UserType.Teacher)
            {
                return BadRequest($"Member with id {model.TeacherId} is not a Teacher.");
            }

            await _unitOfWork.Examens.CreateAsync(model);
            await _context.SaveChangesAsync(cancellationToken);

            return CreatedAtAction(nameof(GetExamen), new { id = model.Id }, model);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutExamen(int id, Examen model, CancellationToken cancellationToken)
        {
            var existingExamen = await _unitOfWork.Examens.GetByIdAsync(id);
            if (existingExamen == null)
                return NotFound();

            existingExamen.Name = model.Name ?? existingExamen.Name;
            // Ajoute ici d'autres propriétés si nécessaire

            _context.Examens.Update(existingExamen);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteExamen(int id, CancellationToken cancellationToken)
        {
            var examen = await _unitOfWork.Examens.GetByIdAsync(id);
            if (examen == null)
                return NotFound();

            _context.Examens.Remove(examen);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

      

    }
}
