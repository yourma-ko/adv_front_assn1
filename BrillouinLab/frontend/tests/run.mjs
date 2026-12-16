import { strict as assert } from 'node:assert';
import { readFileSync } from 'node:fs';
import ts from 'typescript';

// Run the same pure TypeScript functions that Angular imports, without a browser.
const source = readFileSync(new URL('../src/app/core/metrics.ts', import.meta.url), 'utf8');
const { outputText } = ts.transpileModule(source, {
  compilerOptions: { module: ts.ModuleKind.ES2022, target: ts.ScriptTarget.ES2022 }
});
const { summarize, filterMethods, upsertRating } = await import('data:text/javascript;base64,' + Buffer.from(outputText).toString('base64'));
const methods = [
  { id: 'a', name: 'Gaussian Filtering', tags: ['blur'], category: 'denoising', supportedNoiseTypes: ['gaussian'], supportedDimensions: [2, 3] },
  { id: 'b', name: 'Median Filtering', tags: ['median'], category: 'denoising', supportedNoiseTypes: ['impulse'], supportedDimensions: [2] },
  { id: 'c', name: 'Contrast', tags: [], category: 'enhancement', supportedNoiseTypes: [], supportedDimensions: [2] }
];
const previous = Object.freeze([{ methodId: 'a', rating: 3 }]);
const added = upsertRating(previous, { methodId: 'c', rating: 5 });
const changed = upsertRating(added, { methodId: 'a', rating: 4 });
assert.equal(previous.length, 1);
assert.equal(added[1].rating, 3);
assert.equal(summarize([], []).average, null);
assert.equal(summarize(methods, []).remaining, 3);
assert.equal(summarize(methods, added).average, 4);
assert.equal(summarize(methods, changed).average, 4.5);
assert.equal(summarize(methods, changed).rated, 2);
assert.deepEqual(summarize(methods, added).categories.map(x => x.percent), [50, 100]);
assert.deepEqual(filterMethods(methods, ' BLUR ', 'denoising', 3), [methods[0]]);
assert.deepEqual(filterMethods(methods, 'impulse', '', 2), [methods[1]]);
assert.deepEqual(filterMethods(methods, 'median', '', 3), []);
assert.deepEqual(filterMethods(methods, '', 'enhancement', 0), [methods[2]]);
console.log('PASS — 12 assertions covering filters, immutable updates and dashboard metrics.');
