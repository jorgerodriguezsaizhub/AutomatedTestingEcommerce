import { Page, Locator } from "@playwright/test";

export class SuccessPage{
    readonly page: Page;

    readonly backToCatalogueButton: Locator;

    constructor(page: Page) {
        this.page = page;

        this.backToCatalogueButton = page.getByTestId('back-to-catalogue');
    }

    async goBackToCatalogue() {
        await this.backToCatalogueButton.click();
    }
}