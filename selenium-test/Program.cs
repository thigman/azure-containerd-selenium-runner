using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

var options = new ChromeOptions();
options.AddArgument("--headless=new");
options.AddArgument("--no-sandbox");
options.AddArgument("--disable-dev-shm-usage");

using var driver = new ChromeDriver(options);

driver.Navigate().GoToUrl("https://www.google.com");

Console.WriteLine("TITLE: " + driver.Title);

driver.Quit();