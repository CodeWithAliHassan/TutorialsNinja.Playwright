using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;

namespace TutorialsNinja.Playwright.Helpers;

public class ExtentManager
{
    private static ExtentReports? _extent;
    private static ExtentSparkReporter? _sparkReporter;

    public static ExtentReports GetInstance()
    {
        if (_extent == null)
        {
            // Go to project root (from bin/Debug/netXX.0 → up 3 levels)
            var projectRoot = Path.GetFullPath(Path.Combine(
                TestContext.CurrentContext.WorkDirectory, "..", "..", ".."));

            var reportDir = Path.Combine(projectRoot, "ExtentReports");
            Directory.CreateDirectory(reportDir);

            var reportPath = Path.Combine(reportDir, $"ExtentReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");

            _sparkReporter = new ExtentSparkReporter(reportPath);
            _sparkReporter.Config.DocumentTitle = "TutorialsNinja Playwright Report";
            _sparkReporter.Config.ReportName = "Automation Test Report";
            _sparkReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Standard;

            _extent = new ExtentReports();
            _extent.AttachReporter(_sparkReporter);

            _extent.AddSystemInfo("Application", "TutorialsNinja Demo");
            _extent.AddSystemInfo("Environment", "QA");
            _extent.AddSystemInfo("Browser", "Chromium");
        }

        return _extent;
    }

    public static void Flush()
    {
        _extent?.Flush();
    }
}