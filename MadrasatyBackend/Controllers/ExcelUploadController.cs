using Microsoft.AspNetCore.Mvc;
using System.Data;
using ExcelDataReader;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Entities.Users;
using Microsoft.AspNetCore.Authorization;
using AutoMapper.Execution;
using MadrasatyBackend.Application.Common.Interfaces;
using QuranRecitation.Data.Model;
using BCrypt.Net;

using MadrasatyBackend.Application.Common.Exceptions;

using MediatR;

using WebAPI.Controllers;
using AutoMapper;




namespace MadrasatyBackend.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ExcelUploadController : ApiControllerBase
    {

        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public ExcelUploadController(IApplicationDbContext context, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _context = context;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            Console.WriteLine("ExcelUploadController initialized"); // Ajout temporaire

        }

        [HttpPost]
        [Route("UploadClassroomsExcel")]
        public async Task<ActionResult<string>> UploadClassroomsExcel(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Selected file is empty.");

            try
            {
                var dataSet = CheckAndGetRecordsFile(file, out string message);
                if (!string.IsNullOrEmpty(message))
                    return BadRequest(message);

                var table = dataSet.Tables[0];
                var classrooms = new List<Classroom>();

                for (int i = 0; i < table.Rows.Count; i++)
                {
                    var classroom = new Classroom
                    {
                        Name = table.Rows[i][0].ToString(),
                        NumberChair = int.TryParse(table.Rows[i][1].ToString(), out int chairs) ? chairs : 0,
                        NumberDesk = int.TryParse(table.Rows[i][2].ToString(), out int desks) ? desks : 0,
                        NumberProjector = int.TryParse(table.Rows[i][3].ToString(), out int projectors) ? projectors : 0,
                        SchoolId = 1 // à adapter selon ton use-case
                    };

                    classrooms.Add(classroom);
                }

                await _context.Classrooms.AddRangeAsync(classrooms, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return Ok("Excel file uploaded and classrooms created successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("EXCEPTION: " + ex.ToString());
                return BadRequest("An error occurred during upload.");
            }
        }

        [HttpPost]
        [Route("UploadMembersExcel")]
        public async Task<ActionResult<string>> UploadMembersExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Le fichier est vide ou non fourni.");

            try
            {
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                using var stream = file.OpenReadStream();
                using var reader = ExcelDataReader.ExcelReaderFactory.CreateReader(stream);

                var result = reader.AsDataSet();
                var table = result.Tables[0];

                // Affiche les 5 premières lignes dans la console (juste pour debug)
                for (int i = 0; i < Math.Min(5, table.Rows.Count); i++)
                {
                    var row = table.Rows[i];
                    Console.WriteLine($"Row {i}: {string.Join(", ", row.ItemArray)}");
                }

                return Ok("Fichier Excel lu avec succès !");
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur lors du traitement : {ex.Message}");
            }
        }



        private DataSet CheckAndGetRecordsFile(IFormFile file, out string message)
        {
            message = string.Empty;
            using var stream = file.OpenReadStream();
            using IExcelDataReader reader = file.FileName.EndsWith(".xls")
                ? ExcelReaderFactory.CreateBinaryReader(stream)
                : file.FileName.EndsWith(".xlsx")
                    ? ExcelReaderFactory.CreateOpenXmlReader(stream)
                    : throw new Exception("Unsupported file format.");

            return reader.AsDataSet();
        }
    }
}