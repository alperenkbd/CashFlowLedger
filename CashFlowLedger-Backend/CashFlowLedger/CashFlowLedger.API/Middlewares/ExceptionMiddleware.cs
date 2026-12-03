using CashFlowLedger.Business.Exceptions;

namespace CashFlowLedger.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
            catch (BusinessException ex)
            {
                context.Response.StatusCode = ex.StatusCode;
                await context.Response.WriteAsJsonAsync(new { message = ex.Message, correlationId = CorrelationId(context) });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new { message = "Beklenmeyen bir hata oluştu.", correlationId = CorrelationId(context) });
            }
        }

        private static string? CorrelationId(HttpContext context)
        {
            return context.Items[CorrelationIdMiddleware.ItemKey] as string;
        }
    }
}
