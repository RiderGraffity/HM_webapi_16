using System.Net;
using System.Net.Mail;

namespace HM_webapi_7.ServicesInterfaces.Email
{
    public class EmailServis : IEmailServis
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailServis> _logger;

        public EmailServis(IConfiguration configuration, ILogger<EmailServis> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public bool SendConfirmationCode(string email, string code)
        {
            var host = _configuration["Smtp:Host"];
            if (string.IsNullOrWhiteSpace(host))
            {
                _logger.LogWarning("SMTP is not configured. Confirmation code for {Email}: {Code}", email, code);
                return true;
            }

            try
            {
                var port = int.TryParse(_configuration["Smtp:Port"], out var parsedPort) ? parsedPort : 587;
                var enableSsl = !bool.TryParse(_configuration["Smtp:EnableSsl"], out var parsedSsl) || parsedSsl;
                var user = _configuration["Smtp:User"];
                var password = _configuration["Smtp:Password"];
                var from = _configuration["Smtp:From"];
                if (string.IsNullOrWhiteSpace(from))
                {
                    from = user;
                }

                using var client = new SmtpClient(host, port)
                {
                    EnableSsl = enableSsl
                };

                if (!string.IsNullOrWhiteSpace(user))
                {
                    client.Credentials = new NetworkCredential(user, password);
                }

                using var message = new MailMessage(from!, email)
                {
                    Subject = "Email confirmation code",
                    Body = $"Your email confirmation code: {code}"
                };

                client.Send(message);
                _logger.LogInformation("Confirmation code sent to {Email}", email);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send confirmation code to {Email}", email);
                return false;
            }
        }
    }
}
