using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using AutoMapper;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Application.Common.Queries;
using MadrasatyBackend.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using WebAPI.Controllers;
namespace MadrasatyBackend.Controllers
{
    [ApiController]

    public class EventsController : ApiControllerBase
    {
      
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public EventsController(IApplicationDbContext context, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _context = context;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public async Task<ActionResult<int>> PostEvent(Event model, CancellationToken cancellationToken)
        {
            try
            {
                var entity = _mapper.Map<Event>(model);

                _context.Events.Add(entity);
                await _context.SaveChangesAsync(cancellationToken);

                return entity.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return -1;
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Event>> GetEvent(int id, CancellationToken cancellationToken)
        {
            var eventEntity = await _unitOfWork.Events.GetByIdAsync(id);
            if (eventEntity == null)
            {
                throw new NotFoundException(nameof(Event), id);
            }

            return Ok(_mapper.Map<Event>(eventEntity));
        }

        [HttpGet]
        public async Task<IActionResult> GetEvents([FromQuery] FetchDetails request, CancellationToken cancellationToken)
        {
            if (request.PageNumber < 1)
                request.PageNumber = 1;

            int skip = (request.PageNumber - 1) * request.PageSize;
            int take = request.PageSize;

            IEnumerable<Event> events;
            int totalCount;

            if (request.itemID > 0)
            {
                totalCount = await _unitOfWork.Events.GetCountAsync(e => e.SchoolId == request.itemID);
                events = await _unitOfWork.Events.GetAllByKeyAsync(e => e.SchoolId == request.itemID, skip, take);
            }
            else
            {
                totalCount = await _unitOfWork.Events.GetCountAsync();
                events = await _unitOfWork.Events.GetAllAsync(skip, take);
            }

            var result = _mapper.Map<List<Event>>(events);
            var pagedResult = new PaginatedList<Event>(result, totalCount, request.PageNumber, request.PageSize);

            return Ok(pagedResult);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutEvent(int id, [FromBody] Event model, CancellationToken cancellationToken)
        {
            var existingEvent = await _unitOfWork.Events.GetByIdAsync(id);
            if (existingEvent == null)
            {
                throw new NotFoundException(nameof(Event), id);
            }

            // Mettre à jour uniquement les champs que tu souhaites réellement modifier
            if (!string.IsNullOrEmpty(model.Name))
            {
                existingEvent.Name = model.Name;
            }

            if (model.StartDate != default)
            {
                existingEvent.StartDate = model.StartDate;
            }

            if (model.EndDate != default)
            {
                existingEvent.EndDate = model.EndDate;
            }

            if (model.SchoolId != 0)
            {
                existingEvent.SchoolId = model.SchoolId;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEvent(int id, CancellationToken cancellationToken)
        {
            var existingEvent = await _unitOfWork.Events.GetByIdAsync(id);
            if (existingEvent == null)
            {
                throw new NotFoundException(nameof(Event), id);
            }

            _context.Events.Remove(existingEvent);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
    }
}