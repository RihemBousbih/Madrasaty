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



namespace MadrasatyBackend.Controllers
{
    public class TermsController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public TermsController(IApplicationDbContext context, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _context = context;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            

        }

        // POST: api/Terms
        [HttpPost]
        [Route("")]
        public async Task<ActionResult<int>> PostTerm(Term model, CancellationToken cancellationToken)
        {
            try
            {
                var entity = _mapper.Map<Term>(model);
                await _unitOfWork.Terms.CreateAsync(entity);
                await _context.SaveChangesAsync(cancellationToken);
                return entity.Id;
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message, inner = ex.InnerException?.Message });
            }
        }

        // GET: api/Terms/{id}
        [HttpGet]
        [Route("{id:int}")]
        public async Task<ActionResult<Term>> GetTerm(int id, CancellationToken cancellationToken)
        {
            var term = await _unitOfWork.Terms.GetByIdAsync(id);
            if (term == null)
                throw new NotFoundException(nameof(term), id);

            return Ok(_mapper.Map<Term>(term));
        }

        // GET: api/Terms
        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetTerms([FromQuery] FetchDetails request, CancellationToken cancellationToken)
        {
            if (request.PageNumber < 1)
                request.PageNumber = 1;

            int skip = (request.PageNumber - 1) * request.PageSize;
            int take = request.PageSize;

            IEnumerable<Term> terms;
            int totalCount;

            if (string.IsNullOrWhiteSpace(request.Filter))
            {
                totalCount = await _unitOfWork.Terms.GetCountAsync(t => true);
                terms = await _unitOfWork.Terms.GetAllByKeyAsync(t => true, skip, take);

            }
            else
            {
                totalCount = await _unitOfWork.Terms.GetCountAsync(t =>
                    t.SchoolId == request.itemID && t.Name.Contains(request.Filter));

                terms = await _unitOfWork.Terms.GetAllByKeyAsync(t =>
                    t.SchoolId == request.itemID && t.Name.Contains(request.Filter), skip, take);
            }

            var result = _mapper.Map<List<Term>>(terms);
            var pagedResult = new PaginatedList<Term>(result, totalCount, request.PageNumber, request.PageSize);

            return Ok(pagedResult);
        }

        // PUT: api/Terms/{id}
        // PUT: api/Terms/{id}
        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> PutTerm(int id, Term term, CancellationToken cancellationToken)
        {
            var existingTerm = await _unitOfWork.Terms.GetByIdAsync(id);
            if (existingTerm == null)
                throw new NotFoundException(nameof(term), id);

            existingTerm.Name = term.Name;
            existingTerm.StartDate = term.StartDate;
            existingTerm.EndDate = term.EndDate;
            existingTerm.Recurrence = term.Recurrence;

            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }


        // DELETE: api/Terms/{id}
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> DeleteTerm(int id, CancellationToken cancellationToken)
        {
            var term = await _unitOfWork.Terms.GetByIdAsync(id);
            if (term == null)
            {
                // Term non trouvé : retourner NotFound (404)
                return NotFound(new { message = $"Term with id {id} not found." });
            }

            await _unitOfWork.Terms.DeleteAsync(term);
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(new { message = $"Term with id {id} deleted successfully." });
        }

    }
}