using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;

namespace TBOO.Reporter;

public static class ReporterManager
{
    private static readonly Lazy<ExtentReports> _extent = new(() =>
    {
        string reportDirectory = Path.Combine(
            TestContext.CurrentContext.WorkDirectory,
            "TestResults");

        Directory.CreateDirectory(reportDirectory);

        ExtentSparkReporter sparkReporter = new ExtentSparkReporter(
            Path.Combine(reportDirectory, "ExtentReport.html"));

        sparkReporter.Config.DocumentTitle = "Automation Test Report";
        sparkReporter.Config.ReportName = "Test Execution";

        ExtentReports extent = new ExtentReports();
        extent.AttachReporter(sparkReporter);

        return extent;
    });

    private static readonly AsyncLocal<ExtentTest> _currentTest = new();

    public static ExtentReports Instance => _extent.Value;

    public static ExtentTest CurrentTest
    {
        get => _currentTest.Value ??
            throw new NullReferenceException($"test instance is null. create instance first using {nameof(CreateTest)} method");
        set => _currentTest.Value = value;
    }

    public static ExtentTest CreateTest(string testName)
    {
        return Instance.CreateTest(testName);
    }

}
