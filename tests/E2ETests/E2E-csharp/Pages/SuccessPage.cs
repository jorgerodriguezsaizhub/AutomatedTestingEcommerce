using Microsoft.Playwright;
namespace E2E_csharp.Pages;

public class SuccessPage
{
    private readonly IPage _page;
    public ILocator SuccessMessage { get; }
    private readonly ILocator _backToCatalogueButton;

    public SuccessPage(IPage page)
    {
        _page = page;
        SuccessMessage = _page.GetByTestId("success-message");
        _backToCatalogueButton = _page.GetByTestId("back-to-catalogue");
    }

    public async Task GoBackToCatalogueAsync()
    {
        await _backToCatalogueButton.ClickAsync();
    }
}