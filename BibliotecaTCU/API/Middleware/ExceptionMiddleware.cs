using AB;
using FL;

namespace API.Middleware;
public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try { await next(context); }
        catch (BusinessException ex) { context.Response.StatusCode=StatusCodes.Status400BadRequest; await context.Response.WriteAsJsonAsync(new ApiResponse<object>(false,ex.Message,null,[ex.Message])); }
        catch (Exception ex) { logger.LogError(ex,"Error no controlado");context.Response.StatusCode=500;await context.Response.WriteAsJsonAsync(new ApiResponse<object>(false,"Ocurrió un error interno.",null)); }
    }
}
