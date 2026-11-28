
using AutenticacionSegura.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AutenticacionSegura.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminController : Controller
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    // MOSTRAR TODOS LOS USUARIOS
    public async Task<IActionResult> Index()
    {
        var usuarios = await _adminService.GetUsersAsync();

        return View(usuarios);
    }

    // CAMBIAR ROL
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarRol(
        string userId,
        string nuevoRol)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? string.Empty;

        var resultado = await _adminService.SetUserRoleAsync(
            userId, nuevoRol, adminId);

        if (resultado.Succeeded)
        {
            TempData["Mensaje"] =
                "El rol del usuario se actualizó correctamente.";
        }
        else
        {
            TempData["Error"] = string.Join(
                " ", resultado.Errors.Select(e => e.Description));
        }

        return RedirectToAction(nameof(Index));
    }

    // ACTIVAR O DESACTIVAR CUENTA
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(
        string userId,
        bool activo)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? string.Empty;

        var resultado = await _adminService.SetUserStatusAsync(
            userId, activo, adminId);

        if (resultado.Succeeded)
        {
            TempData["Mensaje"] = activo
                ? "La cuenta fue activada correctamente."
                : "La cuenta fue desactivada correctamente.";
        }
        else
        {
            TempData["Error"] = string.Join(
                " ", resultado.Errors.Select(e => e.Description));
        }

        return RedirectToAction(nameof(Index));
    }
}
