using NUnit.Framework;
using OpenQA.Selenium;

namespace TBOO.Reporter.Screenshots;

public static class ScreenShotHelper
{
    public static string CaptureScreenshot(IWebDriver driver)
    {
        string directory = Path.Combine(
            TestContext.CurrentContext.WorkDirectory,
            "TestResults",
            "Screenshots");

        Directory.CreateDirectory(directory);

        string fileName = $"{TestContext.CurrentContext.Test.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.png";

        string filePath = Path.Combine(directory, fileName);

        Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();

        screenshot.SaveAsFile(filePath);

        return $"./Screenshots/{fileName}";
    }
}
