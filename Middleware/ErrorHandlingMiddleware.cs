namespace StudentPortal.Diagnostics.Middleware;

public class ErrorHandlingMiddleware{
    private readonly RequestDelegate _next;

    public ErrorHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
{
    // Сначала передаём запрос дальше
    await _next(context);
    
    // Проверяем, не начался ли уже ответ
    if (context.Response.HasStarted)
        return; // Выходим, если ответ уже отправляется
    
    // Потом проверяем результат
    if (context.Response.StatusCode == 404)
    {
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync("Not Found - Resource does not exist");
    }
    else if (context.Response.StatusCode == 403)
    {
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync("Access Denied - Invalid or missing token");
    }
}
}