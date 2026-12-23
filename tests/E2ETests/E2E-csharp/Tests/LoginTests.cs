using System.Text.RegularExpressions;
using E2E_csharp.Pages;

namespace E2E_csharp.Tests;

public class LoginTests : BaseE2ETests
{
    [Test]
    public async Task CorrectLogin()
    {
        LoginPage loginPage = new LoginPage(Page);
        await loginPage.GoToAsync();
        await loginPage.FillCredentialsAsync("admin", "1234");
        await loginPage.ClickLoginButtonAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"catalogue\.html"));
    }

    [Test]
    public async Task FailLogin()
    {
        LoginPage loginPage = new LoginPage(Page);
        await loginPage.GoToAsync();
        await loginPage.FillCredentialsAsync("fake", "fakepass");
        await loginPage.ClickLoginButtonAsync();
        await Expect(loginPage.LoginMessage).ToHaveTextAsync("Incorrect Credentials :(");
    }
}