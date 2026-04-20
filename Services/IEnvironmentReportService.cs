namespace StudentPortal.Diagnostics.Services;

public interface IEnvironmentReportService
{
    string GetEnvironmentReport();

    DateTime GetStartTime();

    TimeSpan GetUptime();

    string GetSystemInfo();
}