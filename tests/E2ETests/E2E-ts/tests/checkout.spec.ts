import { test, expect } from '@playwright/test';
import { CataloguePage } from '../pages/CataloguePage';
import { CheckoutPage } from '../pages/CheckoutPage';
import { SuccessPage } from '../pages/SuccessPage';

test.beforeEach(async ({request }) => {
    await request.post('/api/reset');
});

test('Checkout a product', async ({ page }) => {
    const cataloguePage = new CataloguePage(page);
    const checkoutPage = new CheckoutPage(page);
    const successPage = new SuccessPage(page);

    await cataloguePage.goto();
    await cataloguePage.addToCartCurrentProducts();
    await expect(cataloguePage.cartCount).toHaveText('4');
    await cataloguePage.goToCheckout();

    await checkoutPage.buyProducts();
    await expect(page).toHaveURL(/success\.html/);

    await successPage.goBackToCatalogue();
    await expect(cataloguePage.productCards.first()).toContainText('Stock: 4');
});

test('Clear Cart', async ({ page }) => {
    const cataloguePage = new CataloguePage(page);
    const checkoutPage = new CheckoutPage(page);

    await cataloguePage.goto();
    await cataloguePage.addToCartCurrentProducts();
    await expect(cataloguePage.cartCount).toHaveText('4');
    
    await cataloguePage.goToCheckout();
    await expect(page).toHaveURL(/checkout\.html/);

    await checkoutPage.clearCart();
    await expect(checkoutPage.productCards).toHaveCount(0);
});

test('Remove an item from cart', async ({ page }) => {
    const cataloguePage = new CataloguePage(page);
    const checkoutPage = new CheckoutPage(page);

    await cataloguePage.goto();
    await cataloguePage.addFirstProductToCart();
    await expect(cataloguePage.cartCount).toHaveText('1');
    await cataloguePage.addFirstProductToCart();
    await expect(cataloguePage.cartCount).toHaveText('2');
    await cataloguePage.goToCheckout();
    await expect(page).toHaveURL(/checkout\.html/);

    await checkoutPage.removeFirstItem();
    await expect(checkoutPage.productCards.first()).toContainText('Amount: 1');
});

test('Checkout Failure', async ({ page }) => {
    const cataloguePage = new CataloguePage(page);
    const checkoutPage = new CheckoutPage(page);

    await cataloguePage.goto();
    await cataloguePage.addToCartCurrentProducts();
    await expect(cataloguePage.cartCount).toHaveText('4');

    await cataloguePage.goToCheckout();
    await expect(page).toHaveURL(/checkout\.html/);

    await checkoutPage.clearCart();
    await expect(checkoutPage.productCards).toHaveCount(0);

    await checkoutPage.buyProducts();
    await expect(checkoutPage.checkoutMessage).toHaveText('Checkout Failed');
});