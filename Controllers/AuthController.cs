using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HM_webapi_7.ServicesInterfaces.Auth;
using HM_webapi_7.ServicesInterfaces.EmailConfirmation;
using HM_webapi_7.Extensions;
using HM_webapi_7.ModelDto;
namespace HM_webapi_7.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServis _authServis;
        private readonly IEmailConfirmationServis _emailConfirmationServis;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthServis authServis,
            IEmailConfirmationServis emailConfirmationServis,
            ILogger<AuthController> logger)
        {
            _authServis = authServis;
            _emailConfirmationServis = emailConfirmationServis;
            _logger = logger;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequestDto request)
        {
            var (status, result) = _authServis.Register(request);

            switch (status)
            {
                case RegisterStatus.UsernameTaken:
                    _logger.LogWarning("Failed to register user: {Username}", request.Username);
                    return Conflict(new
                    {
                        Status = 409,
                        message = "User with this username already exists"
                    });
                case RegisterStatus.EmailTaken:
                    _logger.LogWarning("Failed to register user: {Username}", request.Username);
                    return Conflict(new
                    {
                        Status = 409,
                        message = "User with this email already exists"
                    });
            }

            _logger.LogInformation("User registered successfully: {Username}", request.Username);
            return Ok(new
            {
                Status = 200,
                message = "User registered successfully. Confirmation code was sent to the email",
                user = result!.User,
                token = result.Token
            });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDto request)
        {
            var result = _authServis.Login(request);
            if (result == null)
            {
                _logger.LogWarning("Login failed for user: {Username}", request.Username);
                return Unauthorized(new
                {
                    Status = 401,
                    message = "Invalid username or password"
                });
            }

            _logger.LogInformation("User logged in successfully: {Username}", request.Username);
            return Ok(new
            {
                Status = 200,
                message = "Login successful",
                user = result.User,
                token = result.Token
            });
        }

        [Authorize]
        [HttpPost("confirm-email")]
        public IActionResult ConfirmEmail([FromBody] ConfirmEmailRequestDto request)
        {
            var userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized(new
                {
                    Status = 401,
                    message = "Invalid token"
                });
            }

            var result = _emailConfirmationServis.Confirm(userId.Value, request.Code);

            return result.Status switch
            {
                EmailConfirmationStatus.Success => Ok(new
                {
                    Status = 200,
                    message = "Email confirmed successfully"
                }),
                EmailConfirmationStatus.InvalidCode => BadRequest(new
                {
                    Status = 400,
                    message = "Invalid confirmation code",
                    attemptsLeft = result.AttemptsLeft
                }),
                EmailConfirmationStatus.CodeExpired => BadRequest(new
                {
                    Status = 400,
                    message = "Confirmation code has expired. Request a new code"
                }),
                EmailConfirmationStatus.CodeNotRequested => BadRequest(new
                {
                    Status = 400,
                    message = "Confirmation code was not requested"
                }),
                EmailConfirmationStatus.AlreadyConfirmed => BadRequest(new
                {
                    Status = 400,
                    message = "Email is already confirmed"
                }),
                EmailConfirmationStatus.TooManyAttempts => StatusCode(StatusCodes.Status429TooManyRequests, new
                {
                    Status = 429,
                    message = "Too many failed attempts. Request a new code"
                }),
                _ => NotFound(new
                {
                    Status = 404,
                    message = "User not found"
                })
            };
        }

        [Authorize]
        [HttpPost("resend-confirmation")]
        public IActionResult ResendConfirmation()
        {
            var userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized(new
                {
                    Status = 401,
                    message = "Invalid token"
                });
            }

            var result = _emailConfirmationServis.Resend(userId.Value);

            switch (result.Status)
            {
                case EmailConfirmationStatus.Success:
                    return Ok(new
                    {
                        Status = 200,
                        message = "Confirmation code was sent to the email"
                    });
                case EmailConfirmationStatus.AlreadyConfirmed:
                    return BadRequest(new
                    {
                        Status = 400,
                        message = "Email is already confirmed"
                    });
                case EmailConfirmationStatus.ResendTooSoon:
                    Response.Headers.RetryAfter = result.RetryAfterSeconds.ToString();
                    return StatusCode(StatusCodes.Status429TooManyRequests, new
                    {
                        Status = 429,
                        message = "Code was sent recently. Try again later",
                        retryAfterSeconds = result.RetryAfterSeconds
                    });
                case EmailConfirmationStatus.SendFailed:
                    return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                    {
                        Status = 503,
                        message = "Failed to send the email. Try again later"
                    });
                default:
                    return NotFound(new
                    {
                        Status = 404,
                        message = "User not found"
                    });
            }
        }
    }
}
