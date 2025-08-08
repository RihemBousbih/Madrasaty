
using AutoMapper;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Application.Common.Queries;
using MadrasatyBackend.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using WebAPI.Controllers;
namespace MadrasatyBackend.Controllers

{
    public class SchoolsController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public SchoolsController(IApplicationDbContext context, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _context = context;
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        [Route("")]
        public async Task<ActionResult<int>> PostSchool(School model, CancellationToken cancellationToken)
        {
            try
            {
                var entity = _mapper.Map<School>(model);

                _context.Schools.Add(entity);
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
        public async Task<ActionResult<School>> GetSchool(int id, CancellationToken cancellationToken)
        {
            var school = await _unitOfWork.Schools.GetByIdAsync(id);

            if (school == null)
            {
                throw new NotFoundException(nameof(School), id);
            }

            return Ok(_mapper.Map<School>(school));
        }

        [HttpGet]
        public async Task<IActionResult> GetSchools([FromQuery] FetchDetails request, CancellationToken cancellationToken)
        {
            if (request.PageNumber < 1)
                request.PageNumber = 1;

            int skip = (request.PageNumber - 1) * request.PageSize;
            int take = request.PageSize;

            IEnumerable<School> schools;
            int totalCount;

            if (string.IsNullOrWhiteSpace(request.Filter))
            {
                totalCount = await _unitOfWork.Schools.GetCountAsync();
                schools = await _unitOfWork.Schools.GetAllAsync(skip, take);
            }
            else
            {
                totalCount = await _unitOfWork.Schools.GetCountAsync(s => s.Name.Contains(request.Filter));
                schools = await _unitOfWork.Schools.GetAllByKeyAsync(s => s.Name.Contains(request.Filter), skip, take);
            }

            var result = _mapper.Map<List<School>>(schools);
            var pagedResult = new PaginatedList<School>(result, totalCount, request.PageNumber, request.PageSize);

            return Ok(pagedResult);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutSchool(int id, School model)
        {
            var existingSchool = await _unitOfWork.Schools.GetByIdAsync(id);
            if (existingSchool == null)
                return NotFound();

            // Mise à jour manuelle
            if (!string.IsNullOrEmpty(model.Name))
                existingSchool.Name = model.Name;

            if (!string.IsNullOrEmpty(model.Street))
                existingSchool.Street = model.Street;

            // etc. pour les autres champs

            await _unitOfWork.SaveAsync();
            return NoContent();
        }







        [HttpDelete("{id:int}")]
        public async Task<Unit> DeleteSchool(int id, CancellationToken cancellationToken)
        {
            var existingSchool = await _unitOfWork.Schools.GetByIdAsync(id);

            if (existingSchool == null)
            {
                throw new NotFoundException(nameof(School), id);
            }

            _context.Schools.Remove(existingSchool);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}