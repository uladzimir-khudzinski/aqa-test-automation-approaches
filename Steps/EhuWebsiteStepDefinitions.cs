using EhuWebTests.Pages;
using Reqnroll;
using Shouldly;
using EhuWebTests.TestData;

namespace EhuBddTests.Steps
{
    [Binding]
    public class EhuWebsiteStepDefinitions
    {
        private HomePage _homePage;
        private AboutPage? _aboutPage;
        private SearchResultsPage? _searchResultsPage;
        private ContactPage _contactPage;

        public EhuWebsiteStepDefinitions()
        {
            _homePage = new HomePage();
            _contactPage = new ContactPage();
        }

        [Given(@"I am on the EHU home page")]
        public void GivenIAmOnTheEHUHomePage()
        {
            _homePage.OpenHomePage();
        }

        [When(@"I navigate to the About page")]
        public void WhenINavigateToTheAboutPage()
        {
            _aboutPage = _homePage.GoToAboutPage();
        }

        [Then(@"I should be on the About page")]
        public void ThenIShouldBeOnTheAboutPage()
        {
            _aboutPage.ShouldNotBeNull();
            _aboutPage.ShouldSatisfyAllConditions(
                () => _aboutPage.CurrentUrl.ShouldBe(EhuTestData.Urls.About),
                () => _aboutPage.PageTitle.ShouldBe(EhuTestData.ExpectedTitles.About),
                () => _aboutPage.GetContentTitle().ShouldBe(EhuTestData.ExpectedTitles.About)
            );
        }

        [When(@"I search for ""(.*)""")]
        public void WhenISearchFor(string query)
        {
            _searchResultsPage = _homePage.Search(query);
        }

        [Then(@"the search results page URL should contain the query")]
        public void ThenTheSearchResultsPageURLShouldContainTheQuery()
        {
            _searchResultsPage.ShouldNotBeNull();
            _searchResultsPage.UrlContainsQuery().ShouldBeTrue();
        }

        [When(@"I change the language to ""(.*)""")]
        public void WhenIChangeTheLanguageTo(string language)
        {
            _homePage.ChangeLanguage(language);
        }

        [Then(@"the URL should correspond to the ""(.*)"" version of the site")]
        public void ThenTheURLShouldCorrespondToTheVersionOfTheSite(string languageCode)
        {
            var expectedUrl = EhuTestData.Urls.Language(languageCode);
            _homePage.CurrentUrl.ShouldBe(expectedUrl);
        }

        [Given(@"I am on the Contact Us page")]
        public void GivenIAmOnTheContactUsPage()
        {
            _contactPage.OpenConactPage();
        }

        [Then(@"all contact elements should be visible")]
        public void ThenAllContactElementsShouldBeVisible()
        {
            _contactPage.ShouldSatisfyAllConditions(
                p => p.IsEmailVisible().ShouldBeTrue(),
                p => p.IsPhoneLtVisible().ShouldBeTrue(),
                p => p.IsPhoneByVisible().ShouldBeTrue(),
                p => p.IsFacebookVisible().ShouldBeTrue(),
                p => p.IsVkVisible().ShouldBeTrue()
            );
        }
    }
}
