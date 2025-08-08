using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Models;

using MadrasatyBackend.Domain.Entities;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebAPI.Controllers;
using MadrasatyBackend.Application.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace MadrasatyBackend.Controllers
{
    public class SeancesController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public SeancesController(IApplicationDbContext context, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _context = context;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        [Route("")]
        public async Task<ActionResult<int>> PostSeance(Seance model, CancellationToken cancellationToken)
        {
            try
            {
                var entity = _mapper.Map<Seance>(model);
                await _unitOfWork.Seances.CreateAsync(entity);
                await _context.SaveChangesAsync(cancellationToken);
                return entity.Id;
            }
            catch (Exception ex)
            {
                // Pour debugging uniquement : retourne le message complet
                return BadRequest(new { error = ex.Message, inner = ex.InnerException?.Message });
            }
        }



        [HttpGet("id")]
        public async Task<ActionResult<Seance>> GetSeance(int id, CancellationToken cancellationToken)
        {
            var seance = await _unitOfWork.Seances.GetByIdAsync(id);
            if (seance == null)
                throw new NotFoundException(nameof(seance), id);

            return Ok(_mapper.Map<Seance>(seance));
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetSeances([FromQuery] FetchDetails request, CancellationToken cancellationToken)
        {
            if (request.PageNumber < 1)
                request.PageNumber = 1;

            int skip = (request.PageNumber - 1) * request.PageSize;
            int take = request.PageSize;

            IQueryable<Seance> query = _context.Seances.AsQueryable();

            // Appliquer filtre itemID uniquement s'il est fourni (> 0)
            if (request.itemID > 0)
            {
                query = query.Where(s => s.ClassroomId == request.itemID);
            }

            if (!string.IsNullOrWhiteSpace(request.Filter))
            {
                query = query.Where(s => s.Title.Contains(request.Filter));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var seances = await query.Skip(skip).Take(take).ToListAsync(cancellationToken);

            var result = _mapper.Map<List<Seance>>(seances);
            var pagedResult = new PaginatedList<Seance>(result, totalCount, request.PageNumber, request.PageSize);

            return Ok(pagedResult);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutSeance(int id, [FromBody] Seance seance, CancellationToken cancellationToken)
        {
            var existingSeance = await _context.Seances.FindAsync(new object[] { id }, cancellationToken);

            if (existingSeance == null)
                return NotFound($"Seance with id {id} not found.");

            // Mise à jour manuelle pour garantir le mapping correct
            existingSeance.Title = seance.Title;
            existingSeance.Remarques = seance.Remarques;
            existingSeance.StartDate = seance.StartDate;
            existingSeance.Duration = seance.Duration;
            existingSeance.ClassroomId = seance.ClassroomId;
            existingSeance.CourseId = seance.CourseId;
            existingSeance.TermId = seance.TermId;
            existingSeance.TeacherId = seance.TeacherId;

            _context.Seances.Update(existingSeance);
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(new { message = "Seance updated successfully", id = existingSeance.Id });
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteSeance(int id, CancellationToken cancellationToken)
        {
            var seance = await _context.Seances.FindAsync(new object[] { id }, cancellationToken);

            if (seance == null)
                return NotFound($"Seance with id {id} not found.");

            _context.Seances.Remove(seance);
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(new { message = "Seance deleted successfully", id });
        }
    }

   }