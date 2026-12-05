namespace HM_webapi_7.Midleware
{
    public class CheckRequestOnExeptionsMidleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CheckRequestOnExeptionsMidleware> _logger;

        public CheckRequestOnExeptionsMidleware(
                RequestDelegate next,
                ILogger<CheckRequestOnExeptionsMidleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing request");

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.Clear();
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(new
                {
                    status = 500,
                    message = ex.Message
                });
            }
        }
    }
}