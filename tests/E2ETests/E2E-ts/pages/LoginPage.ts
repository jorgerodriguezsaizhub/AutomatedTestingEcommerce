import { Page, Locator } from '@playwright/test';

/** Page Object for the Login page. */
export class LoginPage{
    readonly page: Page;
    private readonly userName: Locator;
    private readonly password: Locator;
    private readonly loginButton: Locator;
    readonly loginMessage: Locator;

    constructor(page: Page) {
        this.page = page;
        this.userName = page.getByTestId('username-input');
        this.password = page.getByTestId('password-input');
        this.loginButton = page.getByTestId('login-button');
        this.loginMessage = page.getByTestId('login-message');
    }

    async goto() {
        await this.page.goto('/');
    }

    async fillCredentials(name: string, pass: string) {
        await this.userName.fill(name);
        await this.password.fill(pass);
    }

    async clickLoginButton() {
        await this.loginButton.click();
    }
}