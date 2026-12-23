import { test, expect } from '@playwright/test';
import { LoginPage } from '../pages/LoginPage';

test('Correct Login', async ({ page }) => {
    const loginPage = new LoginPage(page);
    await loginPage.goto();
    await loginPage.fillCredentials("admin", "1234");
    await loginPage.clickLoginButton();

    await expect(page).toHaveURL(/catalogue\.html/);
});

test('Fail Login', async ({ page }) => {
    const loginPage = new LoginPage(page);
    await loginPage.goto();
    await loginPage.fillCredentials("fake", "fakepass");
    await loginPage.clickLoginButton();

    await expect(loginPage.loginMessage).toHaveText('Incorrect Credentials :(');
});