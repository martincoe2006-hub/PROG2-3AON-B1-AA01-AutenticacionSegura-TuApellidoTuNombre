
using Microsoft.AspNetCore.Identity;
using AutenticacionSegura.Models;

namespace AutenticacionSegura.Data
{
    public static class SeedData
    {
        public static async Task InicializarRoles(
            IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = serviceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var configuration = serviceProvider
                .GetRequiredService<IConfiguration>();

            string[] roles = { "Cliente", "Administrador" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Obtener el correo del administrador desde la configuración
            var correoAdmin = configuration["SeedAdminEmail"];

            if (string.IsNullOrWhiteSpace(correoAdmin))
            {
                return;
            }

            var usuarioAdmin = await userManager
                .FindByEmailAsync(correoAdmin);

            if (usuarioAdmin != null)
            {
                if (!await userManager.IsInRoleAsync(
                    usuarioAdmin, "Administrador"))
                {
                    var resultado = await userManager.AddToRoleAsync(
                        usuarioAdmin, "Administrador");

                    if (!resultado.Succeeded)
                    {
                        throw new Exception(
                            "No se pudo asignar el rol Administrador.");
                    }
                }

                if (await userManager.IsInRoleAsync(
                    usuarioAdmin, "Cliente"))
                {
                    await userManager.RemoveFromRoleAsync(
                        usuarioAdmin, "Cliente");
                }
            }
        }
    }
}
