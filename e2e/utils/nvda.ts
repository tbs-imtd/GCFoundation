import { test as base, expect, type Page } from '@playwright/test';
import { nvda, NVDAKeyCodeCommands, WindowsKeyCodes, WindowsModifiers } from '@guidepup/guidepup';

/**
 * Playwright fixture that runs the real NVDA screen reader (Guidepup's portable build) next to a visible browser.
 *
 * Keys are sent through Playwright into the page, never as OS-level keystrokes, so nothing typed can reach another
 * window. The only OS-level keys are window switches (Alt+Escape), used only when NVDA reports that the test page is
 * not the window in front, and NVDA's own read-title and stop-speech commands. NVDA's "activate" command is never used.
 */

const SWITCH_WINDOW = { keyCode: [WindowsKeyCodes.Escape], modifiers: [WindowsModifiers.Alt] };
const MAX_SWITCHES = 15;

// Letters and digits only: NVDA speaks "GCFoundation" as "GC Foundation" and reads some punctuation aloud.
const clean = (value: string) => value.toLowerCase().replace(/[^\p{L}\p{N}]+/gu, '');

/** Brings the browser window to the front and confirms, through NVDA, that it is the window NVDA is reading. */
async function focusBrowser(page: Page) {
  const title = clean(await page.title());
  await page.bringToFront();

  const heard: string[] = [];

  for (let attempt = 0; attempt <= MAX_SWITCHES; attempt += 1) {
    await nvda.perform(NVDAKeyCodeCommands.reportTitle);
    const spoken = await nvda.lastSpokenPhrase();
    heard.push(spoken);

    if (title && clean(spoken).includes(title)) {
      return;
    }

    await nvda.perform(SWITCH_WINDOW, { capture: false });
    await page.waitForTimeout(500);
  }

  throw new Error(`NVDA never reported the test page as the active window; stopping before sending any keys. Window titles heard: ${heard.join(' | ')}`);
}

export interface Speech {
  /**
   * Runs `action` (Playwright keys, focus moves) and returns what NVDA said during it and until it had been silent
   * for a second. End the action by waiting for the page state that triggers the speech, so nothing is cut off.
   * The first call checks, through NVDA, that the test page is the window in front.
   */
  during(action: () => Promise<unknown>): Promise<string>;
}

export const test = base.extend<{ speech: Speech }>({
  speech: async ({ page }, use) => {
    await nvda.start();

    try {
      let checkedWindow = false;

      await use({
        during: async action => {
          if (!checkedWindow) {
            await focusBrowser(page);
            checkedWindow = true;
          }

          const { spokenPhrase } = await nvda.capture(action, { capture: true });
          return spokenPhrase.replace(/\s+/g, ' ').trim();
        }
      });
    } finally {
      await nvda.stop().catch(() => undefined);
    }
  }
});

export { expect };
