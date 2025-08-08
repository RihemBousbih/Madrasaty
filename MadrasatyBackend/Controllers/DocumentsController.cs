using Microsoft.AspNetCore.Mvc;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Application.Common.Queries;
using MadrasatyBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using WebAPI.Controllers;

namespace MadrasatyBackend.Controllers
{

    public class DocumentsController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;

        public DocumentsController(IApplicationDbContext context, IUnitOfWork unitOfWork)
        {
            _context = context;
            _unitOfWork = unitOfWork;
        }

        [HttpGet("all")]
        public async Task<ActionResult<List<Document>>> GetAllDocuments(CancellationToken cancellationToken)
        {
            var documents = await _unitOfWork.Documents.GetAllAsync();
            return Ok(documents);
        }



        // GET: api/Documents/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Document>> GetDocument(int id, CancellationToken cancellationToken)
        {
            var document = await _unitOfWork.Documents.GetByIdAsync(id);
            if (document == null)
            {
                throw new NotFoundException(nameof(Document), id);
            }

            return Ok(document);
        }

        // POST: api/Documents
        [HttpPost]
        public async Task<ActionResult<int>> PostDocument([FromBody] Document document, CancellationToken cancellationToken)
        {
            _context.Documents.Add(document);
            await _context.SaveChangesAsync(cancellationToken);

            return CreatedAtAction(nameof(GetDocument), new { id = document.Id }, document.Id);
        }

        // PUT: api/Documents/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDocument(int id, [FromBody] Document document, CancellationToken cancellationToken)
        {
            if (id != document.Id)
            {
                return BadRequest("ID mismatch between URL and body.");
            }

            var existingDocument = await _unitOfWork.Documents.GetByIdAsync(id);
            if (existingDocument == null)
            {
                throw new NotFoundException(nameof(Document), id);
            }

            // Mise à jour seulement si la valeur n'est pas null ou default
            if (!string.IsNullOrEmpty(document.Name))
                existingDocument.Name = document.Name;

            if (!string.IsNullOrEmpty(document.Description))
                existingDocument.Description = document.Description;

            if (!string.IsNullOrEmpty(document.DocumentUrl))
                existingDocument.DocumentUrl = document.DocumentUrl;

            if (document.SchoolId != 0)  // ou autre valeur par défaut
                existingDocument.SchoolId = document.SchoolId;

            _context.Documents.Update(existingDocument);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }


        // DELETE: api/Documents/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(int id, CancellationToken cancellationToken)
        {
            var document = await _unitOfWork.Documents.GetByIdAsync(id);
            if (document == null)
            {
                throw new NotFoundException(nameof(Document), id);
            }

            _context.Documents.Remove(document);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
    }
}