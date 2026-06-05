using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

int failures = 0;

void RunTest(
    string testName,
    string description,
    Func<IWebDriver, (bool passed, string details)> testLogic)
{
    Console.WriteLine("=======================================");
    Console.WriteLine($"TEST NAME: {testName}");
    Console.WriteLine($"DESCRIPTION: {description}");
    Console.WriteLine("STARTING TEST...");
    Console.WriteLine("---------------------------------------");

    try
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        using var driver = new ChromeDriver(options);

        var (passed, details) = testLogic(driver);

        Console.WriteLine(details);

        if (passed)
        {
            Console.WriteLine($"✅ RESULT: PASS");
        }
        else
        {
            Console.WriteLine($"❌ RESULT: FAIL");
            failures++;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ RESULT: ERROR");
        Console.WriteLine($"Exception: {ex.Message}");
        failures++;
    }

    Console.WriteLine("END TEST");
    Console.WriteLine("=======================================\n");
}

//
// ✅ TEST CASES
//

RunTest(
    "Google Title Validation",
    "Verify that navigating to Google results in a page title containing 'Google'",
    driver =>
    {
        driver.Navigate().GoToUrl("https://www.google.com");

        var title = driver.Title;

        bool passed = title.Contains("Google");

        return (
            passed,
            $"Expected: title contains 'Google'\nActual: '{title}'"
        );
    });

RunTest(
    "Bing Title Validation",
    "Verify that navigating to Bing results in a page title containing 'Bing'",
    driver =>
    {
        driver.Navigate().GoToUrl("https://www.bing.com");

        var title = driver.Title;

        bool passed = title.Contains("Bing");

        return (
            passed,
            $"Expected: title contains 'Bing'\nActual: '{title}'"
        );
    });

RunTest(
    "GitHub Title Validation",
    "Verify that navigating to GitHub results in a page title containing 'GitHub'",
    driver =>
    {
        driver.Navigate().GoToUrl("https://github.com");

        var title = driver.Title;

        bool passed = title.Contains("GitHub");

        return (
            passed,
            $"Expected: title contains 'GitHub'\nActual: '{title}'"
        );
    });

//
// ✅ FINAL RESULT
//

Console.WriteLine("*************** TEST SUMMARY ***************");

if (failures > 0)
{
    Console.WriteLine($"❌ TEST RUN FAILED — {failures} test(s) failed");
    Environment.Exit(1);   // FAIL PIPELINE
}
else
{
    Console.WriteLine("✅ ALL TESTS PASSED");
}
