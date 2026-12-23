import { Page, Locator } from "@playwright/test";

export class CheckoutPage{
    readonly page: Page;

    readonly checkoutButton: Locator;
    readonly clearCartButton: Locator;
    readonly removeItemButtons: Locator;
    readonly productCards: Locator;
    readonly checkoutMessage: Locator;

    constructor(page: Page) {
        this.page = page;

        this.checkoutButton = page.getByTestId('checkout-button');
        this.clearCartButton = page.getByTestId('clear-cart');
        this.removeItemButtons = page.getByTestId('remove-item-button');
        this.productCards = page.getByTestId('product-card');
        this.checkoutMessage = page.getByTestId('checkout-message');
    }

    async buyProducts() {
        await this.checkoutButton.click();
    }

    async clearCart() {
        await this.clearCartButton.click();
    }

    async removeFirstItem() {
        await this.removeItemButtons.first().click();
    }
}