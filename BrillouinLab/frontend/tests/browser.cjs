// Run on a fresh, disposable local demo database. This scenario saves ratings.
const assert = require('node:assert/strict');
const { chromium } = require('playwright');
const fs = require('node:fs');
const path = require('node:path');

async function scenario({ url = 'http://127.0.0.1:4217' } = {}) {
  const browser = await chromium.launch({ channel: process.env.CHROME_CHANNEL || 'chrome', headless: true });
  const page = await browser.newPage({ viewport: { width: 990, height: 720 }, deviceScaleFactor: 1.5 });
  const errors = [];
  page.on('pageerror', err => errors.push(err.message));
  page.setDefaultTimeout(10000);
  const role = (type, name) => page.getByRole(type, { name, exact: true });
  const text = label => page.getByText(label, { exact: true });
  async function shot(name, target = page.locator('body')) {
    if (!process.env.SHOTS) return;
    fs.mkdirSync(process.env.SHOTS, { recursive: true });
    await page.mouse.move(0, 0);
    await target.screenshot({ path: path.join(process.env.SHOTS, name + '.png'), animations: 'disabled' });
  }
  try {
    await page.goto(url + '/methods');
    await page.waitForURL('**/login');
    await shot('login', page.locator('.login-box'));
    await page.getByLabel('Email address').fill('demo@lab.test');
    await page.getByLabel('Password').fill('incorrect');
    await role('button', 'Sign in').click();
    await text('Incorrect email or password.').waitFor();
    await role('button', 'Use demo account').click();
    await page.getByTestId('rated').waitFor();
    assert.equal(await page.getByTestId('rated').innerText(), '3', 'Use a fresh database for this scenario.');
    assert.equal(await page.getByTestId('average').innerText(), '4.00');
    await shot('overview');
    console.log('PASS protected route, invalid login, successful login and dashboard');

    await role('link', 'Recommendations').click();
    await text('Total Variation').waitFor();
    await page.locator('summary').first().click();
    await shot('ranking', page.locator('.suggestion').first());
    await page.route('**/api/recommendations/me*', async route => {
      await new Promise(resolve => setTimeout(resolve, 1600));
      await route.fulfill({ status: 503, contentType: 'application/json', body: '{}' });
    }, { times: 1 });
    await role('button', 'Refresh').click();
    await text('Loading recommendations…').waitFor();
    await shot('loading', page.locator('main'));
    await role('button', 'Retry').waitFor();
    await shot('error', page.locator('main'));
    await role('button', 'Retry').click();
    await text('Bilateral Filtering').waitFor();
    await shot('success', page.locator('.suggestion').first());
    console.log('PASS delayed GET, simulated 503, retry against live API');

    await text('Bilateral Filtering').click();
    const search = page.getByLabel('Search methods');
    await page.getByText('1 matching method', {exact:true}).waitFor();
    await page.getByLabel('Dimensions').selectOption({label:'3D'});
    await text('No matching methods. Try a different filter.').waitFor();
    await role('button','Reset').click();
    await search.fill('filtering');
    await page.getByLabel('Category').selectOption({label:'Denoising'});
    await page.getByLabel('Dimensions').selectOption({label:'2D'});
    await text('3 matching methods').waitFor();
    await role('heading', 'Method catalog').click();
    await shot('filtered');
    await search.fill('bilateral');
    const choose = score => role('group','Rate Bilateral Filtering').getByRole('button',{name:score+' out of 5'});
    await page.route('**/api/interactions', route => route.fulfill({status:503,body:'{}'}), {times:1});
    await choose(5).click();
    await page.getByText('The server did not confirm', {exact:false}).waitFor();
    assert.equal(await page.getByTestId('rated-count').innerText(), '3');
    await choose(5).click();
    await page.locator('.notice').filter({hasText:'Bilateral Filtering rated 5/5.'}).waitFor();
    assert.equal(await page.getByTestId('rated-count').innerText(), '4');
    await shot('saved');
    await role('link','Overview').click();
    assert.equal(await page.getByTestId('average').innerText(), '4.25');
    await role('button','Dismiss').click();
    await shot('updated');
    await shot('metrics', page.locator('.metrics'));
    await role('link','Recommendations').click();
    await text('5 of 5 candidates').waitFor();
    assert.equal(await text('Bilateral Filtering').count(),0);
    console.log('PASS filtering, rejected write, confirmed write, shared totals and exclusion');
    await role('link','Overview').click();
    await page.locator('.recent').first().click();
    await page.route('**/api/interactions', async route => {
      await new Promise(resolve => setTimeout(resolve, 850));
      await route.continue();
    }, {times: 1});
    await choose(4).click();
    assert.equal(await choose(5).isDisabled(), true);
    await role('link', 'Recommendations').click();
    await text('5 of 5 candidates').waitFor();
    await page.locator('.notice').filter({hasText:'Bilateral Filtering rated 4/5.'}).waitFor();
    assert.equal(await page.getByTestId('rated-count').innerText(), '4');
    await role('link', 'Overview').click();
    assert.equal(await page.getByTestId('average').innerText(), '4.00');
    await page.locator('.recent').first().click();
    await choose(5).click();
    await page.locator('.notice').filter({hasText:'Bilateral Filtering rated 5/5.'}).waitFor();
    await role('button','Dismiss').click();
    await role('link','Profile').click();
    await page.getByLabel('Display name').fill('Lab Researcher');
    await role('button','Save changes').click();
    await text('Profile saved.').waitFor();
    await text('Lab Researcher').waitFor();
    await shot('profile', page.locator('main'));
    await role('button','Sign out').click();
    await role('button','Use demo account').click();
    await text('Lab Researcher').waitFor();
    await page.getByTestId('average').waitFor();
    assert.equal(await page.getByTestId('average').innerText(),'4.25');
    await page.setViewportSize({width:390,height:844});
    for (const link of ['Overview','Methods','Recommendations','Profile']) {
      if (link === 'Profile') await role('link','Profile').click();
      else await page.locator('nav a').filter({hasText:link}).click();
      await page.waitForURL('**/' + link.toLowerCase());
      await page.waitForTimeout(220);
      assert.ok(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth), link + ' overflows');
    }
    await page.getByLabel('Display name').fill('Demo Researcher');
    await role('button','Save changes').click();
    await text('Profile saved.').waitFor();
    await role('button','Sign out').click();
    await page.waitForURL('**/login');
    assert.deepEqual(errors, []);
    console.log('PASS re-rating, profile persistence, re-login, mobile navigation and logout');
  } catch(error) {
    console.error('At', page.url(), (await page.locator('body').innerText()).slice(0,1200), errors);
    throw error;
  } finally { await browser.close(); }
}
module.exports = scenario;
if (require.main === module) scenario().catch(e => { console.error(e); process.exitCode=1; });
