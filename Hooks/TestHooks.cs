namespace EhuBddTests.Hooks
{
    [Binding]
    public sealed class TestHooks
    {
        [BeforeScenario]
        public void BeforeScenario()
        {
            DriverSingleton.Instance.GetDriver(BrowserType.Chrome);
        }

        [AfterScenario]
        public void AfterScenario()
        {
            DriverSingleton.Instance.QuitDriver();
        }
    }
}
