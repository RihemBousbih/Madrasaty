using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Domain.Entities;
using WebAPI.Controllers;

namespace MadrasatyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ApiControllerBase
    {
        private readonly IRBAC _rbac;
        private readonly IMapper _mapper;

        public RolesController(IRBAC rbac, IMapper mapper)
        {
            _rbac = rbac;
            _mapper = mapper;
        }

        // GET: api/roles
        [HttpGet]
        public async Task<IActionResult> GetAllRoles(CancellationToken cancellationToken)
        {
            var roles = await _rbac.GetAllRolesAsync();
            return Ok(roles);
        }

        // GET: api/roles/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRole(int id)
        {
            var role = await _rbac.GetRoleByIdAsync(id);
            if (role == null)
                return NotFound();
            return Ok(role);
        }

        // POST: api/roles
        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] Role role)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _rbac.CreateRoleAsync(role);
            return CreatedAtAction(nameof(GetRole), new { id = role.Id }, role);
        }

        // PUT: api/roles/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] Role updatedRole)
        {
            if (id != updatedRole.Id)
                return BadRequest("ID mismatch.");

            var result = await _rbac.UpdateRoleAsync(updatedRole);
            if (!result)
                return NotFound();

            return NoContent();
        }


        // DELETE: api/roles/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var role = await _rbac.GetRoleByIdAsync(id);
            if (role == null)
                return NotFound();

            await _rbac.DeleteRoleAsync(id);
            return NoContent();
        }

        // Existing: GET api/roles/user/{userId}
        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetRolesForUser(int userId, CancellationToken cancellationToken)
        {
            var roles = await _rbac.GetRolesForUserAsync(userId);
            if (roles == null)
                return NotFound($"User with ID {userId} not found.");

            return Ok(roles);
        }
    }
}