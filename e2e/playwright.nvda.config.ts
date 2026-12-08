import { defineConfig, devices } from '@playwright/test';
import * as dotenv from 'dotenv';

dotenv.config();

/**
 * Screen reader tests with the real NVDA (Guidepup). Windows only, one at a time, in a visible browser:
 * NVDA reads whatever window is in front, so these cannot run in parallel or headless.
 * Run with `npm run test:nvda`. See tests/nvda/README.md.
 */
export default defineConfig({
  testDir: './tests/nvda',
  testMatch: '**/*.nvda.ts',
  timeout: 180_000,
  expect: { timeout: 15_000 },
  fullyParallel: false,
  workers: 1,
  retries: 0,
  forbidOnly: !!process.env.CI,
  reporter: [['list'], ['html', { open: 'never', outputFolder: 'playwright-report-nvda' }]],
  use: {
    baseURL: process.env.PLAYWRIGHT_BASE_URL || 'http://localhost:5215',
    headless: false,
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure'
  },
  outputDir: 'test-artifacts-nvda',
  projects: [{ name: 'nvda-chrome', use: { ...devices['Desktop Chrome'], channel: 'chrome', headless: false } }]
});
