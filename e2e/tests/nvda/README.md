# NVDA screen reader tests

These tests run the real NVDA screen reader next to a visible Chrome window and check what it says, using
[Guidepup](https://github.com/guidepup/guidepup). They cover `fdcp-autocomplete` in `List` and `InlineWithList` mode.

They are not part of `npm run test:e2e`. Run them on their own:

```sh
npm run test:nvda
```

`GCFoundation.Web` must be running on port 5215, as for the other browser tests.

## While they run

- Windows only. One test at a time, about 2 minutes for the suite.
- NVDA speaks aloud and Chrome comes to the front. Do not type or click until the run ends: NVDA reads whichever
  window is in front, and a test fails if that is not the test page.
- If your own NVDA is running, Guidepup closes it for the run and starts it again afterwards.
- If a run is killed part-way, close the leftover `nvda.exe` under `%LOCALAPPDATA%\guidepup\` from Task Manager.

## One-time setup

Guidepup uses its own portable copy of NVDA (about 110 MB), kept in `%LOCALAPPDATA%\guidepup\`. Nothing is installed
system-wide.

With Node 24 or later:

```sh
npx @guidepup/setup install nvda
```

With Node 22 that command fails. Do by hand what it does: take the NVDA `version`, `asset` and `sha256` from
`node_modules/@guidepup/guidepup/manifest.json`, download
`https://github.com/guidepup/nvda/releases/download/<version>/<asset>`, check the SHA-256, and unzip it to
`%LOCALAPPDATA%\guidepup\nvda\all\<version>\extracted\` (so that `nvda.exe` is directly in that folder).

`@guidepup/guidepup` is pinned to an exact version because each version expects one specific NVDA build. After
changing it, repeat the setup. `@guidepup/playwright` is not used: it needs a newer Playwright than this project has.
`utils/nvda.ts` does the same job.

## Writing tests

```ts
import { test, expect } from '../../utils/nvda';

test('field is announced', async ({ page, speech }) => {
  await page.goto('/en/components/autocomplete');
  const said = await speech.during(() => page.locator('#employee_input').focus());
  expect(said).toMatch(/combo box/i);
});
```

- `speech.during(action)` returns what NVDA said during the action and until it had been silent for one second.
  Finish the action by waiting for the page state that triggers the speech (for example the live region's text).
- Send keys with Playwright (`locator.press`), never as operating-system keystrokes, so nothing can be typed into
  another window.
- Match short fragments, not whole sentences. NVDA's wording changes between versions, and it adds its own words
  ("combo box, collapsed, has auto complete, editable").
- Files are named `*.nvda.ts` so the main Playwright config does not pick them up.

## What these tests do not show

They show what NVDA with Chrome says. They do not cover JAWS or VoiceOver, other browsers, or whether the wording
is clear to a person. A manual pass is still needed for those.
