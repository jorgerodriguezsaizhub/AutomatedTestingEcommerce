import { Page, Locator } from '@playwright/test';

/** Page Object for the Success page. */
export class SuccessPage{
    readonly page: Page;

    private readonly backToCatalogueButton: Locator;

    constructor(page: Page) {
        this.page = page;

        this.backToCatalogueButton = page.getByTestId('back-to-catalogue');
    }

    async goBackToCatalogue() {
        await this.backToCatalogueButton.click();
    }
}