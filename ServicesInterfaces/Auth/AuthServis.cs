using System.Security.Cryptography;
using AutoMapper;
using HM_webapi_7.ModelDto;
using HM_webapi_7.ServicesInterfaces.Db;
using HM_webapi_7.ServicesInterfaces.EmailConfirmation;
using HM_webapi_7.ServicesInterfaces.Token;

namespace HM_webapi_7.ServicesInterfaces.Auth
{
    public class AuthServis : IAuthServis
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100_000;

        private readonly IDbServis _dbServis;
        private readonly ITokenServis _tokenServis;
        private readonly IEmailConfirmationServis _emailConfirmationServis;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthServis> _logger;

        public AuthServis(
            IDbServis dbServis,
            ITokenServis tokenServis,
            IEmailConfirmationServis emailConfirmationServis,
            IMapper mapper,
            ILogger<AuthServis> logger)
        {
            _dbServis = dbServis;
            _tokenServis = tokenServis;
            _emailConfirmationServis = emailConfirmationServis;
            _mapper = mapper;
            _logger = logger;
        }

        public (RegisterStatus Status, AuthResponseDto? Response) Register(RegisterRequestDto request)
        {
            var username = request.Username.Trim();
            var email = request.Email.Trim().ToLowerInvariant();

            if (_dbServis.GetUserByUsername(username) != null)
            {
                _logger.LogWarning("Registration failed, username {Username} is already taken.", username);
                return (RegisterStatus.UsernameTaken, null);
            }

            if (_dbServis.GetUserByEmail(email) != null)
            {
                _logger.LogWarning("Registration failed, email {Email} is already taken.", email);
                return (RegisterStatus.EmailTaken, null);
            }

            var user = _dbServis.AddUser(username, email, HashPassword(request.Password));
            _emailConfirmationServis.IssueCode(user);

            var response = new AuthResponseDto
            {
                User = _mapper.Map<UserEntityDto>(user),
                Token = _tokenServis.GenerateToken(user)
            };

            return (RegisterStatus.Success, response);
        }

        public AuthResponseDto? Login(LoginRequestDto request)
        {
            var user = _dbServis.GetUserByUsername(request.Username.Trim());

            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("Login failed for username {Username}.", request.Username);
                return null;
            }

            return new AuthResponseDto
            {
                User = _mapper.Map<UserEntityDto>(user),
                Token = _tokenServis.GenerateToken(user)
            };
        }

        private static string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split(':');
            if (parts.Length != 2)
            {
                return false;
            }

            try
            {
                var salt = Convert.FromBase64String(parts[0]);
                var expectedHash = Convert.FromBase64String(parts[1]);
                var actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, expectedHash.Length);
                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
