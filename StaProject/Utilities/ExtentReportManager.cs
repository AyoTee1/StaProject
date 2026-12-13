using System.Globalization;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace StaProject.Utilities;

public static class ExtentReportManager
{
    private static ExtentReports? _extent;
    private static ExtentSparkReporter? _sparkReporter;
    public static ExtentTest? Feature;
    public static ExtentTest? Scenario;

    public static void InitReport()
    {
        var timestamp = DateTime.Now.ToString(
            "yyyyMMdd_HHmmss",
            CultureInfo.InvariantCulture);

        var reportPath = Path.Combine(
            GetProjectRoot(),
            "TestReports",
            $"ExtentReport_{timestamp}.html");

        Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);

        _sparkReporter = new ExtentSparkReporter(reportPath);
        _extent = new ExtentReports();
        _extent.AttachReporter(_sparkReporter);
    }

    public static ExtentReports GetReporter() =>
        _extent ?? throw new InvalidOperationException("ExtentReports is not initialized.");

    public static void FlushReport() => _extent?.Flush();
    
    private static string GetProjectRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            if (directory.GetFiles("*.csproj").Length > 0)
                return directory.FullName;

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the project root directory.");
    }
}