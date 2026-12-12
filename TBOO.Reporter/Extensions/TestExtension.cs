using System.Text.RegularExpressions;
using AventStack.ExtentReports;

namespace TBOO.Reporter.Extensions;

public static class TestExtension
{
    public static void Step(this ExtentTest test, string? description, Action func)
    {
        string desc = GetDelegateMethodName(description, func);

        test.Log(Status.Info, desc);
        func.Invoke();
    }

    public static bool Step(this ExtentTest test, string? description, Func<bool> func)
    {
        string desc = GetDelegateMethodName(description, func);

        test.Log(Status.Info, desc);
        return func.Invoke();
    }

    private static string GetDelegateMethodName(string description, Delegate func)
    {
        Match match = Regex.Match(func.Method.Name, @"^<([^>]+)>");
        string cleanName = match.Success ? match.Groups[1].Value : func.Method.Name;
        string desc = description ?? cleanName;
        return desc;
    }
}