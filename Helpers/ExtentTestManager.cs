using AventStack.ExtentReports;
using NUnit.Framework;

namespace TutorialsNinja.Playwright.Helpers;

public class ExtentTestManager
{
    [ThreadStatic]
    private static ExtentTest? _test;

    public static ExtentTest CreateTest(string testName)
    {
        _test = ExtentManager.GetInstance().CreateTest(testName);
        return _test;
    }

    public static ExtentTest GetTest()
    {
        return _test!;
    }
}