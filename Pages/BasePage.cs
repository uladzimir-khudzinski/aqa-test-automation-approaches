using OpenQA.Selenium;
using EhuWebTests.Drivers;

namespace EhuWebTests.Pages;

public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    public string CurrentUrl => Driver.Url;

    protected BasePage()
    {
        Driver = DriverSingleton.Instance.CurrentDriver;
    }
}
