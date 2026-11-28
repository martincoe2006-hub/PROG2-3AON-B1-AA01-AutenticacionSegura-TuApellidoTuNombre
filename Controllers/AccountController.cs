
using AutenticacionSegura.Services;
using AutenticacionSegura.Services.Email;
using AutenticacionSegura.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionSegura.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IEmailService _emailService;

        public AccountController(
            IAccountService accountService,
            IEmailService emailService)
        {
            _accountService = accountService;
            _emailService = emailService;
        }

        // REGISTRO
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register() => View();

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.RegisterAsync(
                model.Nombre, model.Email, model.Password);

            if (result.Succeeded)
            {
                TempData["Mensaje"] =
                    "Registro exitoso. Ahora puedes iniciar sesión.";

                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // INICIO DE SESIÓN
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login() => View();

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.LoginAsync(
                model.Email, model.Password, model.RememberMe);

            if (result.Succeeded)
                return RedirectToAction("Index", "Home");

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Tu cuenta está temporalmente bloqueada. Intenta nuevamente más tarde.");

                return View(model);
            }

            ModelState.AddModelError(
                string.Empty,
                "Correo electrónico o contraseña incorrectos.");

            return View(model);
        }

        // RECUPERAR CONTRASEÑA
        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(
            ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var token = await _accountService.GeneratePasswordResetTokenAsync(
                model.Email);

            if (token != null)
            {
                var enlace = Url.Action(
                    "ResetPassword",
                    "Account",
                    new { email = model.Email, token = token },
                    protocol: Request.Scheme
                );

                if (enlace != null)
                {
                    await _emailService.EnviarCorreoRecuperacionAsync(
                        model.Email, enlace);
                }
            }

            // MENSAJE GENÉRICO PARA EVITAR REVELAR SI EXISTE EL CORREO
            TempData["Mensaje"] =
                "Si el correo está registrado, recibirás instrucciones para recuperar tu contraseña.";

            return RedirectToAction("ForgotPasswordConfirmation");
        }

        // CONFIRMACIÓN DE RECUPERACIÓN
        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
            => View();

        // MOSTRAR FORMULARIO DE RESTABLECIMIENTO
        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            // EVITAR ALMACENAMIENTO DE INFORMACIÓN SENSIBLE
            Response.Headers["Cache-Control"] = "no-store";
            Response.Headers["Referrer-Policy"] = "no-referrer";

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(token))
            {
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };

            return View(model);
        }

        // PROCESAR RESTABLECIMIENTO
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(
            ResetPasswordViewModel model)
        {
            Response.Headers["Cache-Control"] = "no-store";
            Response.Headers["Referrer-Policy"] = "no-referrer";

            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.ResetPasswordAsync(
                model.Email, model.Token, model.Password);

            if (result.Succeeded)
            {
                TempData["Mensaje"] =
                    "Tu contraseña se ha restablecido correctamente.";

                return RedirectToAction("Login");
            }

            ModelState.AddModelError(
                string.Empty,
                "No se pudo restablecer la contraseña. El enlace puede ser inválido o haber caducado.");

            return View(model);
        }

        // PERFIL DEL USUARIO
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _accountService.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login");

            var model = new ProfileViewModel
            {
                Nombre = user.Nombre,
                Email = user.Email ?? string.Empty
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.UpdateProfileAsync(
                User, model.Nombre);

            if (result.Succeeded)
            {
                TempData["Mensaje"] =
                    "Tu perfil se actualizó correctamente.";

                return RedirectToAction("Profile");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // CAMBIAR CONTRASEÑA
        [HttpGet]
        public IActionResult ChangePassword()
            => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.ChangePasswordAsync(
                User,
                model.PasswordActual,
                model.PasswordNueva);

            if (result.Succeeded)
            {
                TempData["Mensaje"] =
                    "Tu contraseña se cambió correctamente.";

                return RedirectToAction("Profile");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // CERRAR SESIÓN
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutAsync();

            return RedirectToAction("Login");
        }

        // ACCESO DENEGADO
        [AllowAnonymous]
        public IActionResult AccessDenied()
            => View();
    }
}
