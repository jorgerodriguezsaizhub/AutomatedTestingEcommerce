import { Page, Locator } from '@playwright/test';

/** Page Object for the Catalogue page. */
export class CataloguePage{
    
    readonly page: Page;

    private readonly searchProductInput: Locator;
    private readonly searchProductButton: Locator;
    private readonly addToCartButtons: Locator;
    private readonly cartButton: Locator;
    private readonly resetButton: Locator;
    private readonly logoutButton: Locator;

    readonly productCards: Locator;
    readonly cartCount: Locator;

    constructor(page: Page) {
        this.page = page;

        this.searchProductInput = page.getByTestId('search-product-input');
        this.searchProductButton = page.getByTestId('search-product-button');
        this.addToCartButtons = page.getByTestId('add-to-cart-button');
        this.productCards = page.getByTestId('product-card');
        this.cartButton = page.getByTestId('go-to-checkout-button');
        this.resetButton = page.getByTestId('reset-store');
        this.logoutButton = page.getByTestId('log-out');
        this.cartCount = page.getByTestId('cart-count');
    }

    async goto() {
        await this.page.goto('/catalogue.html');
    }

    async searchProduct(productSearch: string) {
        await this.searchProductInput.fill(productSearch);
        await this.searchProductButton.click();
    }

    async addToCartCurrentProducts() {
        // locator.all() does not auto-wait; wait for the first button so /api/products finishes rendering.
        await this.addToCartButtons.first().waitFor();
        for (const button of await this.addToCartButtons.all()) {
            await button.click();
        }
    }

    async addFirstProductToCart() {
        await this.addToCartButtons.first().click();
    }

    async goToCheckout() {
        await this.cartButton.click();
    }

    async logout() {
        await this.logoutButton.click();
    }
}