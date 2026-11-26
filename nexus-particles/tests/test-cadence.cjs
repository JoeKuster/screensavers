'use strict';
// Exercise the compiled scene HTML, not a re-implementation of its clock.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const scene = fs.readFileSync(process.argv[2], 'utf8').match(/<script>\s*([\s\S]*?)<\/script>/)[1];

function fixture() {
  let handle = 0, draws = 0, firstDot, calls = 0;
  const pending = new Map(), handlers = {}, document = { hidden: false, documentElement: { dataset: {} }, addEventListener(name, cb) { handlers[name] = cb; } };
  const reduced = { matches: false, addEventListener(name, cb) { handlers.reduced = cb; } };
  const ctx = new Proxy({ clearRect() { draws++; calls = 0; }, arc(x,y) { if (calls++ === 0) firstDot = [x,y]; }, createLinearGradient() { return { addColorStop() {} }; } }, { get(t, k) { return Reflect.get(t,k) || (() => {}); } });
  document.querySelector = () => ({ getContext() { return ctx; } });
  const global = { document, innerWidth: 1536, innerHeight: 960, devicePixelRatio: 2.5, matchMedia: () => reduced,
    addEventListener(name, cb) { handlers[name] = cb; },
    requestAnimationFrame(cb) { pending.set(++handle, cb); return handle; }, cancelAnimationFrame(id) { pending.delete(id); } };
  global.window = global;
  global.Math = Object.create(Math);
  let seed = 130721;
  global.Math.random = () => ((seed = Math.imul(seed, 1664525) + 1013904223 >>> 0) / 4294967296);
  vm.runInNewContext(scene, global);
  return { document, pending, handlers, reduced, get draws() { return draws; }, get dot() { return firstDot; },
    tick(ms) { for (const [id, cb] of [...pending]) { pending.delete(id); cb(ms); } } };
}

function cadence(hz) {
  const f = fixture();
  f.tick(0);
  const before = f.draws, start = f.dot;
  for (let i=1; i<=hz; i++) f.tick(i*1000/hz);
  return { draws: f.draws-before, displacement: f.dot.map((p,i) => p-start[i]) };
}

const rates = [30, 60, 90, 120].map(hz => ({ hz, ...cadence(hz) }));
console.log(JSON.stringify(rates));
for (const sample of rates) assert.equal(sample.draws, sample.hz, `one new frame per ${sample.hz} Hz display tick`);
for (const sample of rates.slice(1)) for(let axis=0; axis<2; axis++) {
  assert.ok(Math.abs(sample.displacement[axis]-rates[0].displacement[axis]) < 1e-7, 'same node speed on different displays');
}
const f = fixture();
f.tick(0); f.tick(16);
const before = f.dot;
f.tick(2000);
assert.ok(f.dot.every((p,i) => Math.abs(p-before[i]) <= 0.631), 'elapsed time is clamped after a stall');
f.document.hidden = true; f.handlers.visibilitychange();
assert.equal(f.pending.size, 0, 'no updates while hidden');
f.document.hidden = false; f.handlers.visibilitychange();
const resumed = f.dot;
f.tick(6000);
assert.deepEqual(f.dot, resumed, 'resume does not jump');
f.reduced.matches = true; f.handlers.reduced();
assert.equal(f.pending.size, 0, 'system reduced-motion still stops updates');
console.log('Cadence, speed, stall, visibility, and reduced-motion checks passed.');
