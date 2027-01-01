import {mkdirSync, readFileSync, writeFileSync} from 'node:fs';
import {arrow, halo, demo} from './pulse-model.mjs';

const here = new URL('./', import.meta.url);
const dist = new URL('dist/', here);
mkdirSync(dist, {recursive: true});
const read = name => readFileSync(new URL(name, here), 'utf8');
const write = (name, data) => writeFileSync(new URL(name, dist), data);

const html = read('pulse.html')
  .replace('ARROW_DATA', arrow.toString('base64'))
  .replace('HALO_DATA', halo.toString('base64'));
write('index.html', html);
write('使用说明.txt', '\uFEFF' + read('desktop/使用说明.txt'));
write('LICENSE.txt', read('../LICENSE'));
write('pulse-arrow.png', arrow);
write('pulse.png', demo());

// Single 256 × 256 PNG entry. In an ICO directory 0 denotes 256.
const header = Buffer.alloc(22);
header.writeUInt16LE(1, 2);
header.writeUInt16LE(1, 4);
header.writeUInt16LE(1, 10);
header.writeUInt16LE(32, 12);
header.writeUInt32LE(arrow.length, 14);
header.writeUInt32LE(header.length, 18);
write('pulse.ico', Buffer.concat([header, arrow]));
console.log('Built the offline preview and Windows resources in dist/.');
