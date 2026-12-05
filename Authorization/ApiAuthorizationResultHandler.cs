using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace HM_webapi_7.Authorization
{
    public class ApiAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
    {
        private readonly AuthorizationMiddlewareResultHandler _default = new();

        public async Task HandleAsync(
            RequestDelegate next,
            HttpContext context,
            AuthorizationPolicy policy,
            PolicyAuthorizationResult authorizeResult)
        {
            if (authorizeResult.Challenged)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    Status = 401,
                    message = "Authentication is required"
                });
                return;
            }

            if (authorizeResult.Forbidden)
            {
                var emailNotConfirmed = authorizeResult.AuthorizationFailure?.FailedRequirements
                    .OfType<ConfirmedEmailRequirement>()
                    .Any() == true;

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    Status = 403,
                    message = emailNotConfirmed ? "Email is not confirmed" : "Access denied"
                });
                return;
            }

            await _default.HandleAsync(next, context, policy, authorizeResult);
        }
    }
}
