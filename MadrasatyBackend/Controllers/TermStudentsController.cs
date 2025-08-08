using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Entities.Users;
using MadrasatyBackend.Domain.Enums;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebAPI.Controllers;
using Microsoft.EntityFrameworkCore;
using MadrasatyBackend.Application.Common.Queries;
namespace MadrasatyBackend.Controllers

{
    public class TermStudentsController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public TermStudentsController(IApplicationDbContext context, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _context = context;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        // POST: api/TermStudents/{termId}/{studentId}
        [HttpPost]
        [Route("{termId:int}/{studentId:int}")]
        public async Task<IActionResult> AddStudentToTerm(
    int termId,
    int studentId,
    CancellationToken cancellationToken)
        {
            // Récupérer le Term
            var term = await _context.Terms
                .Include(t => t.Students)
                .FirstOrDefaultAsync(t => t.Id == termId, cancellationToken);

            if (term == null)
                throw new NotFoundException(nameof(Term), termId);

            // Récupérer le Student
            var member = await _context.Members
                 .FirstOrDefaultAsync(m => m.Id == studentId && m.Type == UserType.Student, cancellationToken);

            if (member == null)
                throw new NotFoundException(nameof(Member), studentId);

            // Vérifier s'il est déjà dans le term
            if (term.Students.Any(s => s.Id == studentId))
                return BadRequest($"Student with ID {studentId} is already in Term with ID {termId}.");

            // Ajouter le student correctement
            term.Students.Add(member );

            await _context.SaveChangesAsync(cancellationToken);

            return Ok($"Student with ID {studentId} has been added to Term with ID {termId}.");
        }



        // GET: api/TermStudents/{termId}
        // GET: api/TermStudents/{termId}
        [HttpGet]
        [Route("{termId:int}")]
        public async Task<IActionResult> GetStudentsInTerm(
            int termId,
            [FromQuery] FetchDetails request,
            CancellationToken cancellationToken)
        {
            // Utiliser _context avec Include pour charger la collection Many-to-Many correctement
            var term = await _context.Terms
                .Include(t => t.Students)
                .FirstOrDefaultAsync(t => t.Id == termId, cancellationToken);

            if (term == null)
                throw new NotFoundException(nameof(Term), termId);

            // Filtrage dynamique si besoin
            var studentsQuery = term.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Filter))
                studentsQuery = studentsQuery.Where(s =>
                    s.FirstName.Contains(request.Filter) ||
                    s.LastName.Contains(request.Filter));

            // Pagination
            int totalCount = studentsQuery.Count();
            var students = studentsQuery
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            // Mapping
            var result = _mapper.Map<List<Member>>(students);

            var pagedResult = new PaginatedList<Member>(
                result,
                totalCount,
                request.PageNumber,
                request.PageSize);

            return Ok(pagedResult);
        }


        // DELETE: api/TermStudents/{termId}/{studentId}
        [HttpDelete]
        [Route("{termId:int}/{studentId:int}")]
        public async Task<IActionResult> RemoveStudentFromTerm(int termId, int studentId, CancellationToken cancellationToken)
        {
            var term = await _unitOfWork.Terms.GetByIdAsync(termId);
            if (term == null)
                throw new NotFoundException(nameof(Term), termId);

            var sql = "DELETE FROM TermStudents WHERE Term_Id = {0} AND Student_Id = {1}";
            var affectedRows = await (_context as DbContext).Database.ExecuteSqlRawAsync(sql, termId, studentId);

            if (affectedRows == 0)
            {
                return NotFound(new { message = $"Student {studentId} is not assigned to Term {termId}." });
            }

            return Ok(new { message = $"Student {studentId} removed from Term {termId} successfully." });
        }




    }
}