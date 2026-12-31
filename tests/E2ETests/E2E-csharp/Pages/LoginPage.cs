using Microsoft.Playwright;

namespace E2E_csharp.Pages;

/// <summary>
/// Page Object for Logins tests
/// </summary>
public class LoginPage
{
    private readonly IPage _page;
    private readonly ILocator _userName;
    private readonly ILocator _password;

    private readonly ILocator _loginButton;
    public ILocator LoginMessage { get; }

    public LoginPage(IPage page)
    {
        _page = page;

        _userName = _page.GetByTestId("username-input");
        _password = _page.GetByTestId("password-input");
        _loginButton = _page.GetByTestId("login-button");
        LoginMessage = _page.GetByTestId("login-message");
    }

    public async Task GoToAsync()
    {
        await _page.GotoAsync("/");
    }

    public async Task FillCredentialsAsync(string name, string pass)
    {
        await _userName.FillAsync(name);
        await _password.FillAsync(pass);
    }

    public async Task ClickLoginButtonAsync()
    {
        await _loginButton.ClickAsync();
    }
}