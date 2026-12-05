using System.Security.Cryptography;
using System.Text;
using HM_webapi_7.Model;
using HM_webapi_7.ServicesInterfaces.Db;
using HM_webapi_7.ServicesInterfaces.Email;

namespace HM_webapi_7.ServicesInterfaces.EmailConfirmation
{
    public class EmailConfirmationServis : IEmailConfirmationServis
    {
        private readonly IDbServis _dbServis;
        private readonly IEmailServis _emailServis;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailConfirmationServis> _logger;

        public EmailConfirmationServis(
            IDbServis dbServis,
            IEmailServis emailServis,
            IConfiguration configuration,
            ILogger<EmailConfirmationServis> logger)
        {
            _dbServis = dbServis;
            _emailServis = emailServis;
            _configuration = configuration;
            _logger = logger;
        }

        private int CodeLifetimeMinutes =>
            int.TryParse(_configuration["EmailConfirmation:CodeLifetimeMinutes"], out var value) ? value : 10;

        private int MaxAttempts =>
            int.TryParse(_configuration["EmailConfirmation:MaxAttempts"], out var value) ? value : 5;

        private int ResendCooldownSeconds =>
            int.TryParse(_configuration["EmailConfirmation:ResendCooldownSeconds"], out var value) ? value : 60;

        public bool IssueCode(UserEntity user)
        {
            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            var now = DateTime.UtcNow;

            user.EmailConfirmationCodeHash = HashCode(user.Id, code);
            user.EmailConfirmationCodeExpiresAt = now.AddMinutes(CodeLifetimeMinutes);
            user.EmailConfirmationFailedAttempts = 0;
            user.EmailConfirmationLastSentAt = now;
            _dbServis.UpdateUser(user);

            return _emailServis.SendConfirmationCode(user.Email, code);
        }

        public EmailConfirmationResult Confirm(Guid userId, string code)
        {
            var user = _dbServis.GetUserById(userId);
            if (user == null)
            {
                return new EmailConfirmationResult { Status = EmailConfirmationStatus.UserNotFound };
            }

            if (user.IsEmailConfirmed)
            {
                return new EmailConfirmationResult { Status = EmailConfirmationStatus.AlreadyConfirmed };
            }

            if (user.EmailConfirmationCodeHash == null || user.EmailConfirmationCodeExpiresAt == null)
            {
                return new EmailConfirmationResult { Status = EmailConfirmationStatus.CodeNotRequested };
            }

            if (DateTime.UtcNow > user.EmailConfirmationCodeExpiresAt.Value)
            {
                _logger.LogWarning("Confirmation code expired for user {UserId}", userId);
                return new EmailConfirmationResult { Status = EmailConfirmationStatus.CodeExpired };
            }

            if (user.EmailConfirmationFailedAttempts >= MaxAttempts)
            {
                _logger.LogWarning("Confirmation attempts exceeded for user {UserId}", userId);
                return new EmailConfirmationResult { Status = EmailConfirmationStatus.TooManyAttempts };
            }

            var expected = Encoding.UTF8.GetBytes(user.EmailConfirmationCodeHash);
            var actual = Encoding.UTF8.GetBytes(HashCode(user.Id, code));

            if (!CryptographicOperations.FixedTimeEquals(expected, actual))
            {
                user.EmailConfirmationFailedAttempts++;
                _dbServis.UpdateUser(user);

                var attemptsLeft = Math.Max(0, MaxAttempts - user.EmailConfirmationFailedAttempts);
                _logger.LogWarning("Invalid confirmation code for user {UserId}, attempts left: {Left}", userId, attemptsLeft);

                return attemptsLeft == 0
                    ? new EmailConfirmationResult { Status = EmailConfirmationStatus.TooManyAttempts, AttemptsLeft = 0 }
                    : new EmailConfirmationResult { Status = EmailConfirmationStatus.InvalidCode, AttemptsLeft = attemptsLeft };
            }

            user.IsEmailConfirmed = true;
            user.EmailConfirmationCodeHash = null;
            user.EmailConfirmationCodeExpiresAt = null;
            user.EmailConfirmationFailedAttempts = 0;
            _dbServis.UpdateUser(user);

            _logger.LogInformation("Email confirmed for user {UserId}", userId);
            return new EmailConfirmationResult { Status = EmailConfirmationStatus.Success };
        }

        public EmailConfirmationResult Resend(Guid userId)
        {
            var user = _dbServis.GetUserById(userId);
            if (user == null)
            {
                return new EmailConfirmationResult { Status = EmailConfirmationStatus.UserNotFound };
            }

            if (user.IsEmailConfirmed)
            {
                return new EmailConfirmationResult { Status = EmailConfirmationStatus.AlreadyConfirmed };
            }

            if (user.EmailConfirmationLastSentAt != null)
            {
                var nextAllowedAt = user.EmailConfirmationLastSentAt.Value.AddSeconds(ResendCooldownSeconds);
                var remaining = nextAllowedAt - DateTime.UtcNow;
                if (remaining > TimeSpan.Zero)
                {
                    return new EmailConfirmationResult
                    {
                        Status = EmailConfirmationStatus.ResendTooSoon,
                        RetryAfterSeconds = (int)Math.Ceiling(remaining.TotalSeconds)
                    };
                }
            }

            return IssueCode(user)
                ? new EmailConfirmationResult { Status = EmailConfirmationStatus.Success }
                : new EmailConfirmationResult { Status = EmailConfirmationStatus.SendFailed };
        }

        private static string HashCode(Guid userId, string code)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{userId}:{code}")));
        }
    }
}
