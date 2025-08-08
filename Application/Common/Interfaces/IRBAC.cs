using MadrasatyBackend.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadrasatyBackend.Application.Common.Interfaces
{
    public interface IRBAC
    {
        Task<bool> AssignRoleToUserAsync(int userId, string roleName);
        Task<bool> RemoveRoleFromUserAsync(int userId, string roleName);
        Task<IEnumerable<string>?> GetRolesForUserAsync(int userId);
        Task<bool> RoleExistsAsync(string roleName);
        Task<bool> CreateRoleAsync(Role role);

        Task<IEnumerable<Role>> GetAllRolesAsync();
        Task<Role?> GetRoleByIdAsync(int id);
        Task<bool> UpdateRoleAsync(Role role);
        Task<bool> DeleteRoleAsync(int id);
    }
}
