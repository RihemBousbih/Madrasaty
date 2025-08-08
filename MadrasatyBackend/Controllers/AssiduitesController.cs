using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers;


using AutoMapper;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using MadrasatyBackend.Domain.Enums;
using Microsoft.EntityFrameworkCore;


namespace MadrasatyBackend.Controllers
{
    public class AssiduitesController : ApiControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AssiduitesController> _logger;

        public AssiduitesController(IApplicationDbContext context, IMapper mapper, IUnitOfWork unitOfWork, ILogger<AssiduitesController> logger)
        {
            _context = context;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // Obtenir les présences d'un étudiant par son ID
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetStudentAssiduite(int studentId, CancellationToken cancellationToken)
        {
            var assiduites = await _context.Assiduites
                .Where(a => a.StudentId == studentId)
                .Include(a => a.Seance)
                .Include(a => a.Student)  // ici Student est un Member
                .ToListAsync(cancellationToken);

            if (!assiduites.Any())
            {
                return NotFound($"Aucune assiduite trouvée pour l'étudiant {studentId}.");
            }

            var result = assiduites.Select(a => new
            {
                a.SeanceId,
                a.StudentId,
                a.Present,
                StudentFullName = a.Student != null ? a.Student.FullName : "Inconnu",
                SeanceDate = a.Seance != null ? a.Seance.StartDate.ToString("yyyy-MM-dd") : "Non planifiée"
            }).ToList();

            return Ok(result);
        }

        // Obtenir les présences par séance
        [HttpGet("{seanceId:int}")]
        public async Task<IActionResult> GetAssiduiteBySeance(int seanceId, CancellationToken cancellationToken)
        {
            var results = await _context.Assiduites
               .Where(a => a.SeanceId == seanceId)
               .Include(a => a.Student)   // Charger la relation Student (Member)
               .Include(a => a.Seance)    // Charger la relation Seance (si nécessaire)
               .ToListAsync(cancellationToken);

            if (!results.Any())
            {
                return NotFound();
            }

            var models = results.Select(presence => new PresenceModel
            {
                SeanceId = presence.SeanceId,
                StudentId = presence.StudentId,
                FullName = presence.Student?.FullName ?? "Inconnu",
                Present = presence.Present
            }).ToList();



            return Ok(new PaginatedList<PresenceModel>(models, models.Count));
        }

        // Enregistrer une nouvelle présence pour un étudiant
        [HttpPost]
        public async Task<IActionResult> PostAssiduite([FromBody] Assiduite model, CancellationToken cancellationToken)
        {
            try
            {
                // Vérification que l'étudiant existe et qu'il a bien un UserType de "Student"
                var student = await _unitOfWork.Members.GetByIdAsync(model.StudentId);
                if (student == null || student.Type != UserType.Student)
                {
                    return BadRequest("Le membre doit être un étudiant.");
                }

                await _unitOfWork.Assiduites.CreateAsync(model);
                return Ok(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création de la présence.");
                return Problem(detail: ex.Message);
            }
        }

        // Mettre à jour la présence d'un étudiant pour une séance donnée
        [HttpPut("{seanceId:int}/{studentId:int}")]
        public async Task<IActionResult> PutAssiduite(int seanceId, int studentId, [FromBody] Assiduite assiduite, CancellationToken cancellationToken)
        {
            try
            {
                var existingPresence = await _context.Assiduites
                    .FirstOrDefaultAsync(x => x.SeanceId == seanceId && x.StudentId == studentId, cancellationToken);

                if (existingPresence == null)
                    return NotFound($"Présence non trouvée pour SeanceId:{seanceId}, StudentId:{studentId}");

                var student = await _context.Members.FindAsync(studentId);
                if (student == null || student.Type != UserType.Student)
                {
                    return BadRequest("Le membre doit être un étudiant.");
                }

                existingPresence.Present = assiduite.Present;

                await _context.SaveChangesAsync(cancellationToken);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour de la présence.");
                return Problem(detail: ex.Message);
            }
        }


        // Enregistrer plusieurs présences pour une séance (par exemple, tous les étudiants d'un terme)
        [HttpPost("{seanceId:int}/{present:bool}")]
        public async Task<IActionResult> BulkPostAssiduite(int seanceId, bool present, CancellationToken cancellationToken)
        {
            try
            {
                // Utilisation explicite d'EF Core avec Include + ThenInclude
                var seance = await _context.Seances
                    .Include(s => s.Term)
                        .ThenInclude(t => t.Students)
                    .FirstOrDefaultAsync(s => s.Id == seanceId, cancellationToken);

                if (seance == null)
                {
                    return NotFound($"Séance avec l'ID {seanceId} introuvable.");
                }

                var students = seance.Term?.Students;

                if (students == null || !students.Any())
                {
                    return NotFound($"Aucun étudiant trouvé pour SeanceId {seanceId}.");
                }

                // Créer une liste de présences pour les étudiants avec UserType.Student
                var presenceList = students
                    .Where(student => student.Type == UserType.Student) // attention : vérifier le nom exact du champ Type vs UserType
                    .Select(student => new Assiduite
                    {
                        StudentId = student.Id,
                        SeanceId = seanceId,
                        Present = present
                    })
                    .ToList();

                // Enregistrer toutes les présences
                var createdPresences = await _unitOfWork.Assiduites.CreateListAndReturnAsync(presenceList, true);
                var models = _mapper.Map<List<PresenceModel>>(createdPresences);

                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'enregistrement en masse des présences.");
                return Problem(detail: ex.Message);
            }
        }

    }
}