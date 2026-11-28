
using AutenticacionSegura.Models;
using AutenticacionSegura.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutenticacionSegura.Services
{
    public class AdminService : IAdminService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // LISTAR TODOS LOS USUARIOS
        public async Task<List<AdminUserViewModel>> GetUsersAsync()
        {
            var usuarios = await _userManager.Users
                .OrderBy(u => u.Nombre)
                .ToListAsync();

            var resultado = new List<AdminUserViewModel>();

            foreach (var usuario in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(usuario);

                resultado.Add(new AdminUserViewModel
                {
                    Id = usuario.Id,
                    Nombre = usuario.Nombre,
                    Email = usuario.Email ?? string.Empty,
                    Roles = roles.ToList(),
                    Activo = usuario.Activo
                });
            }

            return resultado;
        }

        // CAMBIAR ROL DE USUARIO
        public async Task<IdentityResult> SetUserRoleAsync(
            string userId,
            string newRole,
            string adminId)
        {
            var usuario = await _userManager.FindByIdAsync(userId);

            if (usuario == null)
                return Error("No se encontró el usuario.");

            if (newRole != "Cliente" &&
                newRole != "Administrador")
                return Error("El rol seleccionado no es válido.");

            if (!await _roleManager.RoleExistsAsync(newRole))
                return Error("El rol solicitado no existe.");

            var rolesActuales = await _userManager.GetRolesAsync(usuario);

            if (rolesActuales.Contains(newRole))
                return IdentityResult.Success;

            // EVITAR QUE EL ADMINISTRADOR SE QUITE SU PROPIO ROL
            if (userId == adminId &&
                rolesActuales.Contains("Administrador") &&
                newRole != "Administrador")
            {
                return Error(
                    "No puedes quitarte tu propio rol de Administrador.");
            }

            // PROTECCIÓN DEL ÚLTIMO ADMINISTRADOR ACTIVO
            if (usuario.Activo &&
                rolesActuales.Contains("Administrador") &&
                newRole != "Administrador")
            {
                var administradores =
                    await _userManager.GetUsersInRoleAsync("Administrador");

                var administradoresActivos = administradores
                    .Count(u => u.Activo);

                if (administradoresActivos <= 1)
                {
                    return Error(
                        "No se puede quitar el rol al último administrador activo.");
                }
            }

            var quitarRoles = await _userManager.RemoveFromRolesAsync(
                usuario, rolesActuales);

            if (!quitarRoles.Succeeded)
                return quitarRoles;

            var agregarRol = await _userManager.AddToRoleAsync(
                usuario, newRole);

            if (!agregarRol.Succeeded)
            {
                await _userManager.AddToRolesAsync(
                    usuario, rolesActuales);

                return agregarRol;
            }

            return IdentityResult.Success;
        }

        // ACTIVAR O DESACTIVAR CUENTA
        public async Task<IdentityResult> SetUserStatusAsync(
            string userId,
            bool activo,
            string adminId)
        {
            var usuario = await _userManager.FindByIdAsync(userId);

            if (usuario == null)
                return Error("No se encontró el usuario.");

            if (usuario.Activo == activo)
                return IdentityResult.Success;

            // EVITAR QUE EL ADMINISTRADOR DESACTIVE SU PROPIA CUENTA
            if (userId == adminId && !activo)
            {
                return Error(
                    "No puedes desactivar tu propia cuenta de Administrador.");
            }

            var roles = await _userManager.GetRolesAsync(usuario);

            // PROTECCIÓN DEL ÚLTIMO ADMINISTRADOR ACTIVO
            if (!activo && roles.Contains("Administrador"))
            {
                var administradores =
                    await _userManager.GetUsersInRoleAsync("Administrador");

                var administradoresActivos = administradores
                    .Count(u => u.Activo);

                if (administradoresActivos <= 1)
                {
                    return Error(
                        "No se puede desactivar al último administrador activo.");
                }
            }

            usuario.Activo = activo;

            return await _userManager.UpdateAsync(usuario);
        }

        // GENERAR ERROR DE IDENTITY
        private static IdentityResult Error(string mensaje)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = mensaje
                });
        }
    }
}
