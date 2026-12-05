using HM_webapi_7.Extensions;
using HM_webapi_7.ServicesInterfaces.Db;
using Microsoft.AspNetCore.Authorization;

namespace HM_webapi_7.Authorization
{
    public class ConfirmedEmailHandler : AuthorizationHandler<ConfirmedEmailRequirement>
    {
        private readonly IDbServis _dbServis;

        public ConfirmedEmailHandler(IDbServis dbServis)
        {
            _dbServis = dbServis;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ConfirmedEmailRequirement requirement)
        {
            var userId = context.User.GetUserId();
            if (userId == null)
            {
                return Task.CompletedTask;
            }

            var user = _dbServis.GetUserById(userId.Value);
            if (user != null && user.IsEmailConfirmed)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
