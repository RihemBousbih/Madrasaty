using AutoMapper;
using Domain.Entities.Users;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Domain.Entities.Users;
using MadrasatyBackend.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QuranRecitation.Data.Model;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebAPI.Controllers;


namespace MadrasatyBackend.Controllers
{


    [ApiController]
    [Route("api/[controller]")]

    public class MembersController : ApiControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<Member> _userManager;


        public MembersController(IUnitOfWork unitOfWork, IMapper mapper, UserManager<Member> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;

        }

        /// <summary>
        /// Create a new Member
        /// </summary>
        
        [HttpPost]
        public async Task<ActionResult<int>> PostMember([FromBody] CreateMemberDto dto)
        {
            if (dto == null)
                return BadRequest("DTO cannot be null.");

            var member = new Member
            {
                UserName = dto.Login,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                SchoolId = dto.SchoolId,
                Female = dto.Female ?? false,
                BirthDate = dto.BirthDate,
                Login = dto.Login,
                Type = (UserType)dto.Type,

            };

            var result = await _userManager.CreateAsync(member, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return CreatedAtAction(nameof(GetMember), new { id = member.Id }, member.Id);
        }

        /// <summary>
        /// Get a Member by ID
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Member>> GetMember(int id, CancellationToken cancellationToken)
        {
            var member = await _unitOfWork.Repository<Member>().GetByIdAsync(id);
            if (member == null)
                throw new NotFoundException(nameof(Member), id);

            return Ok(member);
        }

        /// <summary>
        /// Get all Members
        /// </summary>
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Member>>> GetAllMembers(CancellationToken cancellationToken)
        {
            var members = await _unitOfWork.Repository<Member>().GetAllAsync();
            return Ok(members);
        }

        /// <summary>
        /// Update a Member by ID
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutMember(int id, [FromBody] UpdateMemberDto dto, CancellationToken cancellationToken)
        {
            if (dto == null)
                return BadRequest("DTO cannot be null.");

            var existingMember = await _unitOfWork.Repository<Member>().GetByIdAsync(id);
            if (existingMember == null)
                return NotFound($"Member with ID {id} not found.");

            if (dto.FirstName != null)
                existingMember.FirstName = dto.FirstName;
            if (dto.LastName != null)
                existingMember.LastName = dto.LastName;
            if (dto.Email != null)
                existingMember.Email = dto.Email;
            if (dto.Login != null)
                existingMember.Login = dto.Login;
            if (dto.UserName != null)
                existingMember.UserName = dto.UserName;
            if (dto.SchoolId.HasValue)
                existingMember.SchoolId = dto.SchoolId.Value;
            if (dto.Status.HasValue)
                existingMember.Status = dto.Status.Value;
            if (dto.State.HasValue)
                existingMember.State = (MemberStatesEnum)dto.State.Value;

            if (dto.Type.HasValue)
                existingMember.Type = (UserType)dto.Type.Value;

            await _unitOfWork.Repository<Member>().UpdateAsync(existingMember);

            return NoContent();
        }




        /// <summary>
        /// Delete a Member by ID
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMember(int id, CancellationToken cancellationToken)
        {
            var member = await _unitOfWork.Repository<Member>().GetByIdAsync(id);
            if (member == null)
                return NotFound($"Member with ID {id} not found.");

            await _unitOfWork.Repository<Member>().DeleteAsync(member);

            return NoContent();
        }





        /// <summary>
        /// Get all Students
        /// </summary>
        [HttpGet("students")]
        public async Task<ActionResult<IEnumerable<Member>>> GetAllStudents(CancellationToken cancellationToken)
        {
            var allMembers = await _unitOfWork.Repository<Member>().GetAllAsync();
            var students = allMembers.Where(m => m.Type == UserType.Student);
            return Ok(students);

        }

        /// <summary>
        /// Get all Parents
        /// </summary>
        /// <summary>
        /// Get all Parents
        /// </summary>
        [HttpGet("parents")]
        public async Task<ActionResult<IEnumerable<Member>>> GetAllParents(CancellationToken cancellationToken)
        {
            var allMembers = await _unitOfWork.Repository<Member>().GetAllAsync();
            var parents = allMembers.Where(m => m.Type == UserType.Parent);
            return Ok(parents);
        }

        /// <summary>
        /// Get all Personnel
        /// </summary>
        [HttpGet("personnel")]
        public async Task<ActionResult<IEnumerable<Member>>> GetAllPersonnel(CancellationToken cancellationToken)
        {
            var allMembers = await _unitOfWork.Repository<Member>().GetAllAsync();
            var personnel = allMembers.Where(m => m.Type == UserType.Personnel);
            return Ok(personnel);
        }

        /// <summary>
        /// Get all Teachers
        /// </summary>
        [HttpGet("teachers")]
        public async Task<ActionResult<IEnumerable<Member>>> GetAllTeachers(CancellationToken cancellationToken)
        {
            var allMembers = await _unitOfWork.Repository<Member>().GetAllAsync();
            var teachers = allMembers.Where(m => m.Type == UserType.Teacher);
            return Ok(teachers);
        }


    }
}