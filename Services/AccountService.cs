
using AutenticacionSegura.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace AutenticacionSegura.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // REGISTRO
        public async Task<IdentityResult> RegisterAsync(
            string nombre, string email, string password)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Nombre = nombre,
                Activo = true
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
                return result;

            var roleResult = await _userManager.AddToRoleAsync(
                user, "Cliente");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return roleResult;
            }

            return IdentityResult.Success;
        }

        // INICIO DE SESIÓN
        public async Task<SignInResult> LoginAsync(
            string email, string password, bool rememberMe)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || !user.Activo)
                return SignInResult.Failed;

            return await _signInManager.PasswordSignInAsync(
                user.UserName!,
                password,
                rememberMe,
                lockoutOnFailure: true);
        }

        // CERRAR SESIÓN
        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        // GENERAR TOKEN DE RECUPERACIÓN
        public async Task<string?> GeneratePasswordResetTokenAsync(
            string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || !user.Activo)
                return null;

            return await _userManager.GeneratePasswordResetTokenAsync(user);
        }

        // RESTABLECER CONTRASEÑA
        public async Task<IdentityResult> ResetPasswordAsync(
            string email, string token, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || !user.Activo)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "No se pudo completar la recuperación."
                    });
            }

            return await _userManager.ResetPasswordAsync(
                user, token, newPassword);
        }

        // OBTENER USUARIO AUTENTICADO
        public async Task<ApplicationUser?> GetUserAsync(
            ClaimsPrincipal principal)
        {
            return await _userManager.GetUserAsync(principal);
        }

        // ACTUALIZAR PERFIL
        public async Task<IdentityResult> UpdateProfileAsync(
            ClaimsPrincipal principal, string nombre)
        {
            var user = await GetUserAsync(principal);

            if (user == null)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "No se encontró el usuario."
                    });
            }

            user.Nombre = nombre.Trim();

            return await _userManager.UpdateAsync(user);
        }

        // CAMBIAR CONTRASEÑA
        public async Task<IdentityResult> ChangePasswordAsync(
            ClaimsPrincipal principal,
            string passwordActual,
            string passwordNueva)
        {
            var user = await GetUserAsync(principal);

            if (user == null || !user.Activo)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "No se encontró una cuenta activa."
                    });
            }

            var result = await _userManager.ChangePasswordAsync(
                user,
                passwordActual,
                passwordNueva);

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
            }

            return result;
        }
    }
}
