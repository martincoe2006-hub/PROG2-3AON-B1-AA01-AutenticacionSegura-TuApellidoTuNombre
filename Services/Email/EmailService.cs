
namespace AutenticacionSegura.Services.Email
{
    public class EmailService : IEmailService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IWebHostEnvironment environment,
            ILogger<EmailService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public Task EnviarCorreoRecuperacionAsync(
            string destinatario,
            string enlace)
        {
            // EN PRODUCCIÓN NO MOSTRAR NI REGISTRAR EL TOKEN
            if (!_environment.IsDevelopment())
            {
                _logger.LogInformation(
                    "Se solicitó un correo de recuperación. " +
                    "El envío real de correos debe configurarse en producción.");

                return Task.CompletedTask;
            }

            // SIMULACIÓN DE CORREO SOLO EN DESARROLLO
            _logger.LogInformation(
                "SIMULACIÓN DE CORREO DE RECUPERACIÓN");

            _logger.LogInformation(
                "Destinatario: {Destinatario}", destinatario);

            _logger.LogInformation(
                "Enlace de recuperación: {Enlace}", enlace);

            return Task.CompletedTask;
        }
    }
}
