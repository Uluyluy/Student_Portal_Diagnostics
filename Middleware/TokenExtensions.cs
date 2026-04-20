namespace StudentPortal.Diagnostics.Middleware;

public static class TokenExtensions
{
    public static IApplicationBuilder UseToken(
        this IApplicationBuilder builder, 
        string pattern)
    {
        return builder.UseMiddleware<TokenMiddleware>(pattern);
    }
}