using AutoMapper;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Controllers;

namespace MadrasatyBackend.Controllers
{
    public class DisciplinesController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _UnitOfWork;


        public DisciplinesController(IApplicationDbContext context, IMapper mapper, IUnitOfWork UnitOfWork)
        {
            _mapper = mapper;
            _context = context;
            _UnitOfWork = UnitOfWork;
        }
        [HttpPost]
        [Route("")]
        public async Task<ActionResult<int>> PostCourse(Discipline model, CancellationToken cancellationToken)
        {
            try
            {
                var discipline = _mapper.Map<Discipline>(model);
                await _UnitOfWork.Disciplines.CreateAsync(discipline);
                model.Id = discipline.Id;
                return discipline.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return -1;
            }
        }
        // READ ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Discipline>>> GetAll(CancellationToken cancellationToken)
        {
            var disciplines = await _context.Disciplines.ToListAsync(cancellationToken);
            return Ok(disciplines);
        }

        // READ BY ID
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Discipline>> GetById(int id, CancellationToken cancellationToken)
        {
            var discipline = await _context.Disciplines.FindAsync(new object[] { id }, cancellationToken);
            if (discipline == null)
                return NotFound();

            return Ok(discipline);
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Discipline model, CancellationToken cancellationToken)
        {
            var discipline = await _context.Disciplines.FindAsync(new object[] { id }, cancellationToken);
            if (discipline == null)
                return NotFound();

            if (!string.IsNullOrEmpty(model.Name))
                discipline.Name = model.Name;

            try
            {
                // Juste sauvegarder directement via _context pour tester
                await _context.SaveChangesAsync(cancellationToken);
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest("Erreur lors de la mise à jour");
            }
        }




        // DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var discipline = await _context.Disciplines.FindAsync(new object[] { id }, cancellationToken);
            if (discipline == null)
                return NotFound();

            try
            {
                await _UnitOfWork.Disciplines.DeleteAsync(discipline);
                await _UnitOfWork.SaveAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest("Erreur lors de la suppression");
            }
        }
    }
}