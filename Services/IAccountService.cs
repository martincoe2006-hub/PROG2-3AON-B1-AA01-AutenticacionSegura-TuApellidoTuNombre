
using AutenticacionSegura.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace AutenticacionSegura.Services
{
    public interface IAccountService
    {
        Task<IdentityResult> RegisterAsync(
            string nombre, string email, string password);

        Task<SignInResult> LoginAsync(
            string email, string password, bool rememberMe);

        Task LogoutAsync();

        Task<string?> GeneratePasswordResetTokenAsync(
            string email);

        Task<IdentityResult> ResetPasswordAsync(
            string email, string token, string newPassword);

        // Gestión del perfil
        Task<ApplicationUser?> GetUserAsync(
            ClaimsPrincipal principal);

        Task<IdentityResult> UpdateProfileAsync(
            ClaimsPrincipal principal, string nombre);

        // Cambio de contraseña
        Task<IdentityResult> ChangePasswordAsync(
            ClaimsPrincipal principal,
            string passwordActual,
            string passwordNueva);
    }
}
