using Microsoft.Playwright;

namespace E2E_csharp.Pages;

/// <summary>
/// Pago Objecto for Success checkout tests
/// </summary>
public class SuccessPage
{
    private readonly IPage _page;
    private readonly ILocator _backToCatalogueButton;
    public ILocator SuccessMessage { get; }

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