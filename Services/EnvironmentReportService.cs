namespace StudentPortal.Diagnostics.Services;

public class EnvironmentReportService : IEnvironmentReportService
{
    private readonly IWebHostEnvironment _env;
    private readonly DateTime _startTime;

  
    public EnvironmentReportService(IWebHostEnvironment env)
    {
        _env = env;
        _startTime = DateTime.Now;
    }

    public string GetEnvironmentReport()
    {
        return $"""
            Server running since {_startTime:HH:mm:ss}
            Environment: {_env.EnvironmentName}
            """;
    }

    public DateTime GetStartTime() => _startTime;

    public TimeSpan GetUptime() => DateTime.Now - _startTime;

    public string GetSystemInfo()
    {
        return $"""
            .NET Version: {Environment.Version}
            OS: {Environment.OSVersion.Platform}
            Machine: {Environment.MachineName}
            Processors: {Environment.ProcessorCount}
            """;
    }
}