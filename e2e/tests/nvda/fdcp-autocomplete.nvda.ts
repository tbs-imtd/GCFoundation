// What NVDA actually says for fdcp-autocomplete, in both modes. Real NVDA, real Chrome: run with `npm run test:nvda`.
// Phrases are matched on short fragments, not whole sentences, so small wording changes between NVDA versions do not
// break the tests.
import type { Page } from '@playwright/test';
import { test, expect } from '../../utils/nvda';
import { mockDataSource } from '../../utils/autocomplete-data';

const EN = '/en/components/autocomplete';
const FR = '/fr/composants/saisie-semi-automatique';

const PEOPLE = [
  { value: 'P1', text: 'Omar Roy', description: 'Analyst 10' },
  { value: 'P2', text: 'Marie Tremblay', description: 'Advisor 11' },
  { value: 'P3', text: 'Marie Roy', description: 'Director 12' }
];

/** Opens the samples page with the data source mocked, so NVDA's output depends only on the component. */
async function openSamples(page: Page, path = EN) {
  await page.goto(path);
  await expect(page.locator('#colleague')).toHaveAttribute('data-fdcp-autocomplete-initialized', 'true');
  await mockDataSource(page, 'employee', PEOPLE);
  await mockDataSource(page, 'colleague', PEOPLE);
}

const input = (page: Page, id: string) => page.locator(`#${id} [data-fdcp-autocomplete-input]`);
const status = (page: Page, id: string) => page.locator(`#${id} [data-fdcp-autocomplete-status]`);

async function focusField(page: Page, id: string) {
  await input(page, id).scrollIntoViewIfNeeded();
  await input(page, id).focus();
}

/** Types into the field and waits until the live region has the announcement, so NVDA has something to read. */
async function typeAndWait(page: Page, id: string, text: string, announcement: RegExp) {
  await input(page, id).pressSequentially(text, { delay: 120 });
  await expect(status(page, id)).toHaveText(announcement);
}

test.describe('NVDA: list mode (#employee)', () => {
  test('arriving at the field reads label, role, hint and keyboard instructions', async ({ page, speech }) => {
    await openSamples(page);

    const said = await speech.during(() => focusField(page, 'employee'));

    expect(said).toMatch(/Employee/);
    expect(said).toMatch(/combo ?box/i);
    expect(said).toMatch(/Type at least 2 characters/i);
    expect(said).toMatch(/up and down arrow keys/i);
  });

  test('results, the active option and the choice are announced', async ({ page, speech }) => {
    await openSamples(page);
    await speech.during(() => focusField(page, 'employee'));

    const results = await speech.during(() => typeAndWait(page, 'employee', 'mar', /3 results available/));
    expect(results).toMatch(/3 results available/i);

    // NVDA reads the option's name (text and description) and its position in the whole list.
    const option = await speech.during(() => input(page, 'employee').press('ArrowDown'));
    expect(option).toMatch(/Omar Roy/);
    expect(option).toMatch(/Analyst 10/);
    expect(option).toMatch(/1 of 3/);

    const chosen = await speech.during(async () => {
      await input(page, 'employee').press('Enter');
      await expect(status(page, 'employee')).toHaveText(/selected/);
    });
    expect(chosen).toMatch(/Omar Roy selected/i);
  });

  test('typed text that was not picked is reported as invalid when the field is revisited', async ({ page, speech }) => {
    await openSamples(page);
    await focusField(page, 'employee');
    await input(page, 'employee').pressSequentially('zzz', { delay: 120 });
    // The first Tab lands on the clear button, still inside the field; the second leaves it and validation runs.
    await input(page, 'employee').press('Tab');
    await page.keyboard.press('Tab');
    await expect(page.locator('#employee [data-fdcp-autocomplete-error]')).toBeVisible();

    const said = await speech.during(() => focusField(page, 'employee'));
    expect(said).toMatch(/invalid/i);
    expect(said).toMatch(/Select an option from the list/i);
  });
});

test.describe('NVDA: suggestion in the input (#colleague, InlineWithList)', () => {
  test('instructions explain suggestions on arrival', async ({ page, speech }) => {
    await openSamples(page);

    const said = await speech.during(() => focusField(page, 'colleague'));
    expect(said).toMatch(/Colleague/);
    expect(said).toMatch(/filled in as a suggestion/i);
  });

  test('the suggestion is announced with the result count and how to accept it', async ({ page, speech }) => {
    await openSamples(page);
    await speech.during(() => focusField(page, 'colleague'));

    const said = await speech.during(() => typeAndWait(page, 'colleague', 'mar', /Press Enter to accept/));
    await expect(input(page, 'colleague')).toHaveValue('marie Tremblay');

    expect(said).toMatch(/3 results available/i);
    expect(said).toMatch(/Marie Tremblay, Advisor 11 suggested/i);
    expect(said).toMatch(/Press Enter to accept/i);
  });

  test('Enter accepts the suggestion and the choice is announced', async ({ page, speech }) => {
    await openSamples(page);
    await speech.during(() => focusField(page, 'colleague'));
    await speech.during(() => typeAndWait(page, 'colleague', 'mar', /Press Enter to accept/));

    const said = await speech.during(async () => {
      await input(page, 'colleague').press('Enter');
      await expect(status(page, 'colleague')).toHaveText(/selected/);
    });
    expect(said).toMatch(/Marie Tremblay selected/i);
  });

  test('a discarded suggestion is not offered again', async ({ page, speech }) => {
    await openSamples(page);
    await speech.during(() => focusField(page, 'colleague'));
    await speech.during(() => typeAndWait(page, 'colleague', 'mar', /Press Enter to accept/));

    const said = await speech.during(async () => {
      await input(page, 'colleague').press('Escape');
      await expect(input(page, 'colleague')).toHaveValue('mar');
    });
    // NVDA re-reads the field and its instructions here (they mention suggestions in general); what must not come
    // back is the suggestion that was just discarded.
    expect(said).not.toMatch(/Marie Tremblay|suggested/i);
    expect(said).toMatch(/collapsed/i);
  });

  test('arrowing after a suggestion reads the option, not the suggestion', async ({ page, speech }) => {
    await openSamples(page);
    await speech.during(() => focusField(page, 'colleague'));
    await speech.during(() => typeAndWait(page, 'colleague', 'mar', /Press Enter to accept/));

    const said = await speech.during(() => input(page, 'colleague').press('ArrowDown'));
    expect(said).toMatch(/Marie Roy/);
    expect(said).toMatch(/3 of 3/);
    expect(said).not.toMatch(/suggested/i);
  });

  test('French page announces the suggestion in French', async ({ page, speech }) => {
    await openSamples(page, FR);
    await speech.during(() => focusField(page, 'colleague'));

    const said = await speech.during(() => typeAndWait(page, 'colleague', 'mar', /Appuyez sur Entrée/));
    expect(said).toMatch(/Suggestion : Marie Tremblay, Advisor 11/i);
    expect(said).toMatch(/Appuyez sur Entrée pour accepter/i);
  });
});
