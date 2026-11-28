
using System.ComponentModel.DataAnnotations;

namespace AutenticacionSegura.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Debes ingresar tu contraseña actual.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string PasswordActual { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes ingresar una nueva contraseña.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string PasswordNueva { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes confirmar tu nueva contraseña.")]
        [DataType(DataType.Password)]
        [Compare("PasswordNueva",
            ErrorMessage = "Las contraseñas nuevas no coinciden.")]
        [Display(Name = "Confirmar nueva contraseña")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}
