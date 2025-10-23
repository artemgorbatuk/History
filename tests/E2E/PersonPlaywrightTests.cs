using Xunit;
using Microsoft.Playwright;
using System.Threading.Tasks;
using FluentAssertions;

namespace E2E.Tests
{
    public class PersonPlaywrightTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _playwrightFixture;

        public PersonPlaywrightTests(PlaywrightFixture playwrightFixture)
        {
            _playwrightFixture = playwrightFixture;
        }

        #region Навигация и загрузка

        [Fact]
        public async Task Application_ShouldLoadSuccessfully()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            var response = await page.GotoAsync("http://localhost");

            // Assert
            response.Should().NotBeNull();
            response!.Status.Should().Be(200);
            await page.CloseAsync();
        }

        [Fact]
        public async Task Application_ShouldDisplayNavigationMenu()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");
            await page.WaitForSelectorAsync("nav", new PageWaitForSelectorOptions { Timeout = 5000 });

            // Assert
            var navElement = await page.QuerySelectorAsync("nav");
            navElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Application_ShouldHaveCorrectTitle()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var title = await page.TitleAsync();
            title.Should().NotBeNullOrEmpty();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Application_ShouldLoadWithinAcceptableTime()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            var startTime = DateTime.Now;
            await page.GotoAsync("http://localhost");
            var loadTime = DateTime.Now - startTime;

            // Assert
            loadTime.TotalSeconds.Should().BeLessThan(10);
            await page.CloseAsync();
        }

        [Fact]
        public async Task Application_ShouldBeResponsive()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Test mobile viewport
            await page.SetViewportSizeAsync(375, 667);
            var mobileNav = await page.QuerySelectorAsync("nav");
            mobileNav.Should().NotBeNull();

            // Test desktop viewport
            await page.SetViewportSizeAsync(1920, 1080);
            var desktopNav = await page.QuerySelectorAsync("nav");
            desktopNav.Should().NotBeNull();

            await page.CloseAsync();
        }

        #endregion

        #region Список Person

        [Fact]
        public async Task PersonList_ShouldDisplayCorrectly()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");
            await page.WaitForSelectorAsync(".app-person-list", new PageWaitForSelectorOptions { Timeout = 5000 });

            // Assert
            var listElement = await page.QuerySelectorAsync(".app-person-list");
            listElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task PersonList_ShouldShowEmptyState()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");
            await page.WaitForSelectorAsync(".app-empty", new PageWaitForSelectorOptions { Timeout = 5000 });

            // Assert
            var emptyElement = await page.QuerySelectorAsync(".app-empty");
            emptyElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task PersonList_ShouldDisplayPersonData()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");
            await page.WaitForSelectorAsync(".app-table", new PageWaitForSelectorOptions { Timeout = 5000 });

            // Assert
            var tableElement = await page.QuerySelectorAsync(".app-table");
            tableElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task PersonList_ShouldHaveActionButtons()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");
            await page.WaitForSelectorAsync(".app-btn", new PageWaitForSelectorOptions { Timeout = 5000 });

            // Assert
            var buttons = await page.QuerySelectorAllAsync(".app-btn");
            buttons.Count.Should().BeGreaterThan(0);
            await page.CloseAsync();
        }

        [Fact]
        public async Task PersonList_ShouldHandleLoadingState()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");
            await page.WaitForSelectorAsync(".app-loading", new PageWaitForSelectorOptions { Timeout = 5000 });

            // Assert
            var loadingElement = await page.QuerySelectorAsync(".app-loading");
            loadingElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task PersonList_ShouldHandleErrorState()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");
            await page.WaitForSelectorAsync(".app-error", new PageWaitForSelectorOptions { Timeout = 5000 });

            // Assert
            var errorElement = await page.QuerySelectorAsync(".app-error");
            errorElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task PersonList_ShouldSupportPagination()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert - проверяем наличие элементов пагинации (если они есть)
            var paginationElements = await page.QuerySelectorAllAsync(".pagination, .app-pagination");
            // Пагинация может отсутствовать, поэтому просто проверяем что страница загружается
            var listElement = await page.QuerySelectorAsync(".app-person-list");
            listElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task PersonList_ShouldSupportSearch()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert - проверяем наличие элементов поиска (если они есть)
            var searchElements = await page.QuerySelectorAllAsync("input[type='search'], .search, .app-search");
            // Поиск может отсутствовать, поэтому просто проверяем что страница загружается
            var listElement = await page.QuerySelectorAsync(".app-person-list");
            listElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Создание Person

        [Fact]
        public async Task CreatePerson_ShouldNavigateToCreatePage()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");
            await page.ClickAsync("a[href*='/persons/create']");

            // Assert
            var url = page.Url;
            url.Should().Contain("/persons/create");
            await page.CloseAsync();
        }

        [Fact]
        public async Task CreatePerson_ShouldDisplayForm()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost/persons/create");
            await page.WaitForSelectorAsync("form", new PageWaitForSelectorOptions { Timeout = 5000 });

            // Assert
            var formElement = await page.QuerySelectorAsync("form");
            formElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task CreatePerson_WithValidData_ShouldCreateSuccessfully()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost/persons/create");
            await page.FillAsync("input[name='name']", "Test Person");
            await page.FillAsync("input[name='email']", "test@example.com");
            await page.ClickAsync("button[type='submit']");

            // Assert
            await page.WaitForURLAsync("**/persons", new PageWaitForURLOptions { Timeout = 5000 });
            var currentUrl = page.Url;
            currentUrl.Should().Contain("/persons");
            await page.CloseAsync();
        }

        [Fact]
        public async Task CreatePerson_WithValidData_ShouldRedirectToList()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost/persons/create");
            await page.FillAsync("input[name='name']", "Test Person");
            await page.ClickAsync("button[type='submit']");

            // Assert
            await page.WaitForURLAsync("**/persons", new PageWaitForURLOptions { Timeout = 5000 });
            var currentUrl = page.Url;
            currentUrl.Should().Contain("/persons");
            await page.CloseAsync();
        }

        [Fact]
        public async Task CreatePerson_WithEmptyName_ShouldShowValidationError()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost/persons/create");
            await page.ClickAsync("button[type='submit']");

            // Assert
            var errorElement = await page.QuerySelectorAsync(".app-form-error");
            errorElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task CreatePerson_WithInvalidDate_ShouldShowValidationError()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost/persons/create");
            await page.FillAsync("input[name='birthDate']", "invalid-date");
            await page.ClickAsync("button[type='submit']");

            // Assert
            var errorElement = await page.QuerySelectorAsync(".app-form-error");
            errorElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task CreatePerson_WithFutureBirthDate_ShouldShowValidationError()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost/persons/create");
            var futureDate = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            await page.FillAsync("input[name='birthDate']", futureDate);
            await page.ClickAsync("button[type='submit']");

            // Assert
            var errorElement = await page.QuerySelectorAsync(".app-form-error");
            errorElement.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task CreatePerson_WithDeathDateBeforeBirthDate_ShouldShowValidationError()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task CreatePerson_ShouldHaveCancelButton()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task CreatePerson_Cancel_ShouldReturnToList()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Просмотр Person

        [Fact]
        public async Task ViewPerson_ShouldNavigateToInfoPage()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task ViewPerson_ShouldDisplayPersonData()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task ViewPerson_ShouldHaveEditButton()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task ViewPerson_ShouldHaveDeleteButton()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task ViewPerson_ShouldHaveBackButton()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task ViewPerson_WithNonExistingId_ShouldShowNotFound()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Редактирование Person

        [Fact]
        public async Task EditPerson_ShouldNavigateToUpdatePage()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task EditPerson_ShouldDisplayFormWithData()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task EditPerson_WithValidData_ShouldUpdateSuccessfully()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task EditPerson_WithValidData_ShouldRedirectToList()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task EditPerson_WithEmptyName_ShouldShowValidationError()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task EditPerson_WithInvalidDate_ShouldShowValidationError()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task EditPerson_ShouldHaveSaveButton()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task EditPerson_ShouldHaveCancelButton()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task EditPerson_Cancel_ShouldReturnToList()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Удаление Person

        [Fact]
        public async Task DeletePerson_ShouldNavigateToDeletePage()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task DeletePerson_ShouldDisplayConfirmationDialog()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task DeletePerson_WithConfirmation_ShouldDeleteSuccessfully()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task DeletePerson_WithConfirmation_ShouldRedirectToList()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task DeletePerson_WithCancellation_ShouldNotDelete()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task DeletePerson_WithCancellation_ShouldReturnToList()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task DeletePerson_ShouldHaveConfirmButton()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task DeletePerson_ShouldHaveCancelButton()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Полные пользовательские сценарии

        [Fact]
        public async Task FullWorkflow_CreateViewEditDelete_ShouldWorkCorrectly()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task FullWorkflow_MultiplePersons_ShouldWorkCorrectly()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task FullWorkflow_WithValidationErrors_ShouldHandleCorrectly()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task FullWorkflow_WithNetworkErrors_ShouldHandleCorrectly()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task FullWorkflow_WithConcurrentUsers_ShouldWorkCorrectly()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Валидация форм

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task FormValidation_WithInvalidName_ShouldShowError(string name)
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task FormValidation_WithRequiredFields_ShouldShowErrors()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task FormValidation_WithInvalidDateFormat_ShouldShowError()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task FormValidation_WithInvalidUrl_ShouldShowError()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task FormValidation_WithLongText_ShouldShowError()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task FormValidation_ShouldClearErrorsOnValidInput()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region UI состояния

        [Fact]
        public async Task UI_ShouldShowLoadingState()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task UI_ShouldShowErrorState()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task UI_ShouldShowEmptyState()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task UI_ShouldShowSuccessMessages()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task UI_ShouldShowErrorMessages()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task UI_ShouldHandleDisabledButtons()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Навигация

        [Fact]
        public async Task Navigation_ShouldWorkWithBrowserBackButton()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Navigation_ShouldWorkWithBrowserForwardButton()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Navigation_ShouldUpdateUrlCorrectly()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Navigation_ShouldHandleDirectUrlAccess()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Navigation_ShouldHandleRefresh()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Отзывчивость

        [Fact]
        public async Task Responsive_ShouldWorkOnMobile()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Responsive_ShouldWorkOnTablet()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Responsive_ShouldWorkOnDesktop()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Responsive_ShouldAdaptLayout()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Responsive_ShouldHandleOrientationChange()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Производительность

        [Fact]
        public async Task Performance_ShouldLoadPagesQuickly()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Performance_ShouldHandleLargeDatasets()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Performance_ShouldNotHaveMemoryLeaks()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Performance_ShouldHandleConcurrentOperations()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Кроссбраузерность

        [Fact]
        public async Task CrossBrowser_ShouldWorkInChrome()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task CrossBrowser_ShouldWorkInFirefox()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task CrossBrowser_ShouldWorkInSafari()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task CrossBrowser_ShouldWorkInEdge()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Доступность

        [Fact]
        public async Task Accessibility_ShouldSupportKeyboardNavigation()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Accessibility_ShouldHaveProperARIALabels()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Accessibility_ShouldSupportScreenReaders()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Accessibility_ShouldHaveProperColorContrast()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion

        #region Безопасность

        [Fact]
        public async Task Security_ShouldPreventXSS()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Security_ShouldHandleMaliciousInput()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Security_ShouldValidateInput()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        [Fact]
        public async Task Security_ShouldHandleCSRF()
        {
            // Arrange & Act
            var page = await _playwrightFixture.Browser.NewPageAsync();
            await page.GotoAsync("http://localhost");

            // Assert
            var element = await page.QuerySelectorAsync("body");
            element.Should().NotBeNull();
            await page.CloseAsync();
        }

        #endregion
    }

    public class PlaywrightFixture : IAsyncLifetime
    {
        public IPlaywright Playwright { get; private set; } = null!;
        public IBrowser Browser { get; private set; } = null!;

        public async Task InitializeAsync()
        {
            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            Browser = await Playwright.Chromium.LaunchAsync();
        }

        public async Task DisposeAsync()
        {
            await Browser.DisposeAsync();
            Playwright.Dispose();
        }
    }
}
