// Checks the Play listing lengths in ../PLAY-LISTING.md (en-US and pl-PL): name ≤ 30, short ≤ 80, full ≤ 4000, notes
// ≤ 500; and the newest release notes in docs/release-notes (en-US and pl-PL, ≤ 500 each).
//   node store-assets/_src/count.mjs
import { readdirSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const md = readFileSync(join(dirname(fileURLToPath(import.meta.url)), '..', 'PLAY-LISTING.md'), 'utf8');
const block = (heading, text = md) => {
  const at = text.indexOf(heading);
  if (at < 0) throw new Error(`no "${heading}"`);
  const start = text.indexOf('```', at);
  const body = text.indexOf('\n', start) + 1;
  return text.slice(body, text.indexOf('```', body)).replace(/\n$/, '');
};

const checks = [
  ['App name', block('### App name'), 30],
  ['Short description', block('### Short description'), 80],
  ['Full description', block('### Full description'), 4000],
  ['Release notes', block('4. **Release notes**').replace(/<\/?en-US>\n?/g, '').trim(), 500],
  ['App name (pl-PL)', block('### Nazwa aplikacji (pl-PL)'), 30],
  ['Short description (pl-PL)', block('### Krótki opis (pl-PL)'), 80],
  ['Full description (pl-PL)', block('### Pełny opis (pl-PL)'), 4000],
];

const notesDir = join(dirname(fileURLToPath(import.meta.url)), '..', '..', 'docs', 'release-notes');
const newest = readdirSync(notesDir).filter((f) => /^\d+\.\d+\.\d+\.md$/.test(f))
  .sort((a, b) => a.split('.').map(Number).reduce((d, x, i) => d || x - b.split('.').map(Number)[i], 0)).pop();
const notes = readFileSync(join(notesDir, newest), 'utf8');
checks.push([`${newest} notes (en-US)`, block("## What's new on Google Play", notes), 500]);
if (notes.includes('## Co nowego w Sklepie Play')) checks.push([`${newest} notes (pl-PL)`, block('## Co nowego w Sklepie Play', notes), 500]);

for (const [name, text, max] of checks) {
  const n = [...text].length;
  console.log(`${n <= max ? 'ok  ' : 'OVER'} ${name}: ${n} / ${max}`);
  if (n > max) process.exitCode = 1;
}
