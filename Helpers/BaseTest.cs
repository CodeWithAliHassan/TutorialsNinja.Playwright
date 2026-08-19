using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using TutorialsNinja.Playwright.Config;
using AventStack.ExtentReports;

namespace TutorialsNinja.Playwright.Helpers;

public class BaseTest : PageTest
{
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        // Initialize Extent once
        ExtentManager.GetInstance();
    }

    [SetUp]
    public async Task SetUp()
    {
        // Start Extent Test
        ExtentTestManager.CreateTest(TestContext.CurrentContext.Test.Name);

        // Start Tracing
        await Context.Tracing.StartAsync(new()
        {
            Title = TestContext.CurrentContext.Test.Name,
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });

        await Page.GotoAsync(AppConfig.BaseUrl);
    }

    [TearDown]
    public async Task TearDown()
    {
        var testName = TestContext.CurrentContext.Test.Name;
        var status = TestContext.CurrentContext.Result.Outcome.Status;
        var isFailed = status == TestStatus.Failed;

        // Get Project Root (goes up from bin/Debug/netXX.0)
        var projectRoot = Path.GetFullPath(Path.Combine(
            TestContext.CurrentContext.WorkDirectory, "..", "..", ".."));

        // ===== Extent Report Logging =====
        var extentTest = ExtentTestManager.GetTest();

        if (isFailed)
        {
            extentTest.Fail(TestContext.CurrentContext.Result.Message);
            extentTest.Fail(TestContext.CurrentContext.Result.StackTrace);
        }
        else if (status == TestStatus.Passed)
        {
            extentTest.Pass("Test passed successfully");
        }
        else if (status == TestStatus.Skipped)
        {
            extentTest.Skip("Test skipped");
        }

        // ===== Tracing =====
        var tracesDir = Path.Combine(projectRoot, "Traces");
        Directory.CreateDirectory(tracesDir);
        var tracePath = Path.Combine(tracesDir, $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.zip");

        await Context.Tracing.StopAsync(new()
        {
            Path = isFailed ? tracePath : null
        });

        if (isFailed)
        {
            // ===== Screenshot =====
            var screenshotsDir = Path.Combine(projectRoot, "Screenshots");
            Directory.CreateDirectory(screenshotsDir);
            var screenshotPath = Path.Combine(screenshotsDir, $"Screenshot_{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

            await Page.ScreenshotAsync(new()
            {
                Path = screenshotPath,
                FullPage = true
            });

            // Attach to NUnit Test Results
            TestContext.AddTestAttachment(screenshotPath, "Screenshot on Failure");
            TestContext.AddTestAttachment(tracePath, "Playwright Trace");

            // Attach screenshot to Extent Report
            extentTest.AddScreenCaptureFromPath(screenshotPath);

            Console.WriteLine($"Trace saved: {tracePath}");
            Console.WriteLine($"Screenshot saved: {screenshotPath}");
        }
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        ExtentManager.Flush();
    }
}