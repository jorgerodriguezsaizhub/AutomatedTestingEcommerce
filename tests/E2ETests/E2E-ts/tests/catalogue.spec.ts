import { test, expect } from '@playwright/test';
import { CataloguePage } from '../pages/CataloguePage';

test.beforeEach(async ({request }) => {
    await request.post('/api/reset');
});

test('Add product to cart', async ({ page }) => {
    const cataloguePage = new CataloguePage(page);
    await cataloguePage.goto();
    await cataloguePage.addToCartCurrentProducts();
    await expect(cataloguePage.cartCount).toHaveText('4');
});

test('Log Out', async ({ page }) => {
    const cataloguePage = new CataloguePage(page);
    await cataloguePage.goto();
    await cataloguePage.logout();
    await expect(page).toHaveURL(/index\.html/)
});