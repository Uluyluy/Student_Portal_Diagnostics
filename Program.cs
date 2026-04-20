using StudentPortal.Diagnostics.Middleware;
using StudentPortal.Diagnostics.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. РЕГИСТРАЦИЯ СЕРВИСОВ
builder.Services.AddStudentPortalServices();

// Сохраняем информацию о сервисах для endpoint /di/services
var serviceDescriptors = builder.Services.ToList();
builder.Services.AddSingleton(serviceDescriptors);

var app = builder.Build();

// 2. ERROR HANDLING MIDDLEWARE
app.UseMiddleware<ErrorHandlingMiddleware>();

// 3. INLINE MIDDLEWARE
app.Use(async (context, next) =>
{
    Console.WriteLine($"[INLINE] Запрос: {DateTime.Now:HH:mm:ss.fff} - {context.Request.Path}");
    await next.Invoke();
    Console.WriteLine($"[INLINE] Завершен: StatusCode={context.Response.StatusCode}");
});


// 4. USEWHEN (trace=true)
app.UseWhen(
    context => context.Request.Query.ContainsKey("trace") && 
               context.Request.Query["trace"] == "true",
    appBuilder =>
    {
        appBuilder.Use(async (context, next) =>
        {
            Console.WriteLine($"[USEWHEN] Trace для {context.Request.Path}");
            context.Response.Headers.Append("X-Debug-Trace", $"Traced at {DateTime.Now:HH:mm:ss}");
            await next.Invoke();
        });
    }
);


// 5. MAPWHEN (format=plain)
app.MapWhen(
    context => context.Request.Query.ContainsKey("format") && 
               context.Request.Query["format"] == "plain",
    appBuilder =>
    {
        appBuilder.Run(async context =>
        {
            context.Response.ContentType = "text/plain";
            await context.Response.WriteAsync(
                $"Plain Text Response\nTime: {DateTime.Now}\nPath: {context.Request.Path}");
        });
    }
);


// 6. ВЕТКА /tools (вложенные маршруты)
app.Map("/tools", toolsApp =>
{
    toolsApp.Run(async context =>
    {
        if (context.Request.Path == "/time")
        {
            var timeService = context.RequestServices.GetRequiredService<IDateTimeService>();
            await context.Response.WriteAsJsonAsync(new 
            { 
                time = timeService.GetTime(),
                format = "HH:mm:ss"
            });
        }
        else if (context.Request.Path == "/date")
        {
            var timeService = context.RequestServices.GetRequiredService<IDateTimeService>();
            await context.Response.WriteAsJsonAsync(new 
            { 
                date = timeService.GetDate(),
                format = "dd.MM.yyyy"
            });
        }
        else if (context.Request.Path == "/info")
        {
            var envService = context.RequestServices.GetRequiredService<IEnvironmentReportService>();
            var env = context.RequestServices.GetRequiredService<IWebHostEnvironment>();
            
            await context.Response.WriteAsJsonAsync(new
            {
                applicationName = env.ApplicationName,
                environmentName = env.EnvironmentName,
                contentRootPath = env.ContentRootPath,
                webRootPath = env.WebRootPath,
                report = envService.GetEnvironmentReport()
            });
        }
        else
        {
            context.Response.StatusCode = 404;
            await context.Response.WriteAsync("Not Found");
        }
    });
});


// 7. МАРШРУТЫ /secure (с middleware токена)
app.Map("/secure", secureApp =>
{
    secureApp.UseMiddleware<TokenMiddleware>("study2026");
    
    secureApp.Run(async context =>
    {
        // Проверка пути внутри ветки
        if (context.Request.Path == "/report")
        {
            await context.Response.WriteAsJsonAsync(new 
            { 
                message = "Protected report data",
                timestamp = DateTime.Now 
            });
        }
        else if (context.Request.Path == "/admin")
        {
            await context.Response.WriteAsJsonAsync(new 
            { 
                message = "Admin panel",
                role = "administrator"
            });
        }
        else
        {
            context.Response.StatusCode = 404;
            await context.Response.WriteAsync("Not Found");
        }
    });
});


// 8. ENDPOINT /env
app.MapGet("/env", (IWebHostEnvironment env) =>
{
    return Results.Ok(new
    {
        environmentName = env.EnvironmentName,
        applicationName = env.ApplicationName,
        contentRootPath = env.ContentRootPath,
        webRootPath = env.WebRootPath,
        isDevelopment = env.IsDevelopment(),
        isProduction = env.IsProduction()
    });
});


// 9. ENDPOINT /di/services
app.MapGet("/di/services", (List<ServiceDescriptor> serviceDescriptors) =>
{
    var customServices = serviceDescriptors.Where(s => 
        s.ServiceType.Namespace?.Contains("StudentPortal") == true).ToList();

    return Results.Ok(new
    {
        totalServices = serviceDescriptors.Count,
        customServicesCount = customServices.Count,
        services = serviceDescriptors.Take(15).Select(s => new
        {
            serviceType = s.ServiceType.Name,
            lifetime = s.Lifetime.ToString(),
            implementationType = s.ImplementationType?.Name ?? "N/A"
        }).ToList()
    });
});


// 10. ГЛАВНАЯ СТРАНИЦА
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        message = "StudentPortal.Diagnostics API",
        description = "Учебный диагностический веб-сервис",
        endpoints = new
        {
            main = "/",
            tools = "/tools/time, /tools/date, /tools/info",
            secure = "/secure/report (requires token)",
            environment = "/env",
            diagnostics = "/di/services",
            examples = new
            {
                trace = "/tools/time?trace=true",
                plain = "/tools/date?format=plain",
                secure = "/secure/report?token=study2026"
            }
        }
    });
});

app.Run();