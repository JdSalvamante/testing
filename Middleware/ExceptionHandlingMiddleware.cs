using Microsoft.AspNetCore.Mvc;

namespace VINTA_VIP_Module.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                _logger.LogError(ex, "An unhandled exception occurred during request processing.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "text/html";

            var html = $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='utf-8' />
    <meta name='viewport' content='width=device-width, initial-scale=1.0' />
    <title>Error - VINTA VIP Module</title>
    <link rel='stylesheet' href='/lib/bootstrap/dist/css/bootstrap.min.css' />
    <style>
        body {{ background-color: #f8f9fa; }}
        .error-container {{ max-width: 600px; margin: 5rem auto; padding: 2rem; }}
        .error-code {{ font-size: 6rem; font-weight: 700; color: var(--vinta-primary, #602BAA); }}
    </style>
</head>
<body>
    <div class='container error-container text-center'>
        <div class='error-code mb-3'>500</div>
        <h1 class='h3 mb-3'>Internal Server Error</h1>
        <p class='text-muted mb-4'>An unexpected error occurred while processing your request. Please try again later or contact the administrator.</p>
        <div class='alert alert-secondary text-start' style='font-family: monospace; font-size: 0.875rem;'>
            <strong>Error:</strong> {System.Text.Encodings.Web.HtmlEncoder.Default.Encode(exception.Message)}
        </div>
        <a href='/' class='btn btn-primary' style='background-color: var(--vinta-primary, #602BAA); border-color: var(--vinta-primary, #602BAA);'>
            <i class='bi bi-house-door me-2'></i>Return to Home
        </a>
    </div>
</body>
</html>";

            return context.Response.WriteAsync(html);
        }
    }
}
