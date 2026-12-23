import { test, expect } from '@playwright/test';
import { CataloguePage } from "../pages/CataloguePage";

test('Search Existing Product', async ({ page }) => {
    const cataloguePage = new CataloguePage(page);
    await cataloguePage.goto();
    await cataloguePage.searchProduct("Amazing");

    await expect(cataloguePage.addToCartButtons).toHaveCount(1);
});

test('Empty Search', async ({ page }) => {
    const cataloguePage = new CataloguePage(page);
    await cataloguePage.goto();
    await cataloguePage.searchProduct("");

    await expect(cataloguePage.addToCartButtons).toHaveCount(4);
});

test('Incorrect Search', async ({ page }) => {
    const cataloguePage = new CataloguePage(page);
    await cataloguePage.goto();
    await cataloguePage.searchProduct("incorrect");

    await expect(cataloguePage.addToCartButtons).toHaveCount(0);
});