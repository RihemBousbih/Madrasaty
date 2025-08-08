using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;

using MadrasatyBackend.Domain.Entities;

using MadrasatyBackend.Infrastructure.Persistence;


using Microsoft.EntityFrameworkCore;

namespace MadrasatyBackend.Infrastructure.Services
{
    public class RbacService : IRBAC
    {
        private readonly MadrasatyBackendDbContext _context;

        public RbacService(MadrasatyBackendDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AssignRoleToUserAsync(int userId, string roleName)
        {
            // À implémenter si besoin
            return await Task.FromResult(true);
        }

        public async Task<bool> RemoveRoleFromUserAsync(int userId, string roleName)
        {
            // À implémenter si besoin
            return await Task.FromResult(true);
        }

        public async Task<IEnumerable<string>?> GetRolesForUserAsync(int userId)
        {
            var role = await _context.Role.Select(r => r.Name).ToListAsync();
            return role;
        }

        public async Task<bool> RoleExistsAsync(string roleName)
        {
            return await _context.Role.AnyAsync(r => r.Name == roleName);
        }

        public async Task<bool> CreateRoleAsync(Role role)
        {
            _context.Role.Add(role); // ✅ fix
            var created = await _context.SaveChangesAsync();
            return created > 0;
        }

        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            return await _context.Role.ToListAsync(); // ✅ fix
        }

        public async Task<Role?> GetRoleByIdAsync(int id)
        {
            return await _context.Role.FindAsync(id); // ✅ fix
        }

        public async Task<bool> UpdateRoleAsync(Role role)
        {
            var existingRole = await _context.Role.FindAsync(role.Id);
            if (existingRole == null)
                return false;

            existingRole.Name = role.Name;

            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<bool> DeleteRoleAsync(int id)
        {
            var role = await _context.Role.FindAsync(id);
            if (role == null) return false;

            _context.Role.Remove(role);
            var deleted = await _context.SaveChangesAsync();
            return deleted > 0;
        }
    }
}