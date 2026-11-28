
using AutenticacionSegura.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace AutenticacionSegura.Services
{
    public interface IAdminService
    {
        Task<List<AdminUserViewModel>> GetUsersAsync();

        Task<IdentityResult> SetUserRoleAsync(
            string userId,
            string newRole,
            string adminId);

        Task<IdentityResult> SetUserStatusAsync(
            string userId,
            bool activo,
            string adminId);
    }
}
