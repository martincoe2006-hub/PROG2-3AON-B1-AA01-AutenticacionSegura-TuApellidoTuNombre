
namespace AutenticacionSegura.Services.Email
{
    public interface IEmailService
    {
        Task EnviarCorreoRecuperacionAsync(
            string destinatario,
            string enlace);
    }
}
