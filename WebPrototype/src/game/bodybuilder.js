// Builds a smooth, human-proportioned body for a character design, skinned rigidly to the (re-proportioned) KayKit
// skeleton so the CC0 animation clips drive it. One geometry and one draw call per person. Everything is built in the
// skeleton's bind space (y up, facing +z) from the bone positions, in metres scaled to the skeleton (see `k`).
import * as THREE from 'three';
import { mergeGeometries } from 'three/examples/jsm/utils/BufferGeometryUtils.js';

const LONG_SLEEVE = new Set(['thermal', 'button_down', 'rashguard']);
const SHORT_SLEEVE = new Set(['plain_tee', 'graphic_tee', 'polo']);
const CLOSED_OUTER = new Set(['pullover_hoodie', 'puffer', 'windbreaker']);
const BAGGY = { cargo_pants: 1.14, carpenter: 1.16, joggers: 1.04, slim_jeans: 0.95, slacks: 1.02, ball_shorts: 1.22, fight_shorts: 1.1 };
const SHORTS = new Set(['ball_shorts', 'fight_shorts']);
const HIGH_SHOES = new Set(['work_boots', 'court_hightop']);

/**
 * skeleton: the source skeleton (bind pose). Returns a BufferGeometry with position, normal, color, skinIndex, skinWeight.
 */
export function buildBodyGeometry(skeleton, D, bodyHeightUnits) {
  const k = bodyHeightUnits / 1.8;                     // skeleton units per metre
  const idx = new Map(skeleton.bones.map((b, i) => [b.name, i]));
  const P = (name) => new THREE.Vector3().setFromMatrixPosition(skeleton.bones[idx.get(name)].matrixWorld);
  const parts = [], decals = [];
  // A flat textured patch (atlas rect u0,v0,u1,v1) facing +z, rigid to a bone: prints, logos, buckles.
  const decal = (at, w, h, rect, bone, tiltX = 0) => {
    const g = new THREE.PlaneGeometry(w * k, h * k); const uv = g.attributes.uv;
    for (let i = 0; i < uv.count; i++) uv.setXY(i, rect[0] + uv.getX(i) * (rect[2] - rect[0]), rect[1] + uv.getY(i) * (rect[3] - rect[1]));
    if (tiltX) g.applyQuaternion(new THREE.Quaternion().setFromEuler(new THREE.Euler(tiltX, 0, 0)));
    g.translate(at.x, at.y, at.z);
    const n = uv.count, si = new Uint16Array(n * 4), sw = new Float32Array(n * 4), bi = idx.get(bone) ?? 0;
    for (let i = 0; i < n; i++) { si[i * 4] = bi; sw[i * 4] = 1; }
    g.setAttribute('skinIndex', new THREE.BufferAttribute(si, 4)); g.setAttribute('skinWeight', new THREE.BufferAttribute(sw, 4));
    decals.push(g);
  };
  const C = (h) => new THREE.Color(h);
  const skin = C(D.skin), hairC = C(D.hair.color), top = C(D.top.color), outer = D.outer ? C(D.outer.color) : null, pants = C(D.bottoms.color), shoe = C(D.shoes.color);
  const sole = ['work_boots', 'dress_shoes'].includes(D.shoes.type) ? C('#2a221b') : C('#eeece6');
  const m = D.build.muscle, w = D.build.weight, sh = D.build.shoulder, puff = D.outer?.type === 'puffer' ? 1.18 : D.outer ? 1.07 : 1;
  const shirtless = D.top.type === 'none' && !outer;

  const add = (geo, bone, color, extra) => {
    geo.deleteAttribute('uv');
    const n = geo.attributes.position.count, bi = idx.get(bone) ?? 0;
    const col = new Float32Array(n * 3), si = new Uint16Array(n * 4), sw = new Float32Array(n * 4);
    for (let i = 0; i < n; i++) {
      const c = (extra ? extra(geo.attributes.position, i, color) : color) || color;
      col[i * 3] = c.r; col[i * 3 + 1] = c.g; col[i * 3 + 2] = c.b; si[i * 4] = bi; sw[i * 4] = 1;
    }
    geo.setAttribute('color', new THREE.BufferAttribute(col, 3));
    geo.setAttribute('skinIndex', new THREE.BufferAttribute(si, 4));
    geo.setAttribute('skinWeight', new THREE.BufferAttribute(sw, 4));
    if (!geo.index) geo.setIndex([...Array(n).keys()]);
    parts.push(geo); return geo;
  };
  const up = new THREE.Vector3(0, 1, 0);
  // Tapered tube from A to B (radius rA at A, rB at B) with a rounded cap at A; sx/sz squash it across.
  const limb = (A, B, rA, rB, bone, color, { sx = 1, sz = 1, caps = true, seg = 14 } = {}) => {
    const dir = B.clone().sub(A), len = dir.length();
    const g = new THREE.CylinderGeometry(rB * k, rA * k, len, seg, 3, true);
    g.scale(sx, 1, sz);
    g.applyQuaternion(new THREE.Quaternion().setFromUnitVectors(up, dir.normalize()));
    g.translate((A.x + B.x) / 2, (A.y + B.y) / 2, (A.z + B.z) / 2);
    add(g, bone, color);
    if (caps) { blob(A, rA * sx, rA, rA * sz, bone, color); blob(B, rB * sx, rB, rB * sz, bone, color); }
  };
  // Ellipsoid (radii in metres) at a point.
  const blob = (at, rx, ry, rz, bone, color, { rot = null, seg = 16, extra = null, phi = Math.PI, theta0 = 0 } = {}) => {
    const g = new THREE.SphereGeometry(1, seg, Math.max(6, seg * 0.6 | 0), 0, Math.PI * 2, theta0, phi);
    g.scale(rx * k, ry * k, rz * k);
    if (rot) g.applyQuaternion(new THREE.Quaternion().setFromEuler(rot));
    g.translate(at.x, at.y, at.z);
    return add(g, bone, color, extra);
  };
  const box = (at, sx, sy, sz, bone, color, rot = null) => {
    const g = new THREE.BoxGeometry(sx * k, sy * k, sz * k); if (rot) g.applyQuaternion(new THREE.Quaternion().setFromEuler(rot)); g.translate(at.x, at.y, at.z); add(g, bone, color);
  };
  const off = (p, x, y, z) => p.clone().add(new THREE.Vector3(x * k, y * k, z * k));
  const mix = (a, b, t) => a.clone().lerp(b, t);

  // ---- torso
  const torsoC = shirtless ? skin : outer && CLOSED_OUTER.has(D.outer.type) ? outer : outer || top;
  const hips = P('hips'), spine = P('spine'), chest = P('chest'), head = P('head');
  // Lower torso: one smooth lathe from the seat to the ribs (pants below the belt, the top above it).
  const lathe = (pts, base, bone, wx, dz, colorAt) => {
    const g = new THREE.LatheGeometry(pts.map(([r, y]) => new THREE.Vector2(r * k, y * k)), 22);
    g.scale(wx, 1, dz); g.translate(base.x, base.y, base.z); return add(g, bone, null, (pos, i) => colorAt(pos.getY(i) / k - base.y / k, pos.getX(i) / k, pos.getZ(i) / k - base.z / k));
  };
  const belt = 0.08, lowC = outer && CLOSED_OUTER.has(D.outer.type) ? outer : shirtless ? skin : top;
  const span = (chest.y - hips.y) / k;
  lathe([[0.001, -0.11], [0.1, -0.1], [0.15, -0.06], [0.16, 0.0], [0.152, belt], [0.138, belt + 0.07], [0.14, span], [0.15, span + 0.06]], hips, 'spine',
    1 + 0.18 * w, (0.74 + 0.3 * w) * puff, (y, x, z) => (y < belt - 0.012 ? pants : y < belt + 0.012 ? mix(pants, C('#000'), 0.4)
      : D.outer?.type === 'pullover_hoodie' && z > 0.07 && Math.abs(x) < 0.09 && y < belt + 0.12 ? mix(outer, C('#000'), 0.25) : lowC));
  const chestW = (0.165 * (0.92 + 0.3 * sh + 0.12 * m)) * puff, chestD = 0.12 * (0.95 + 0.25 * m) * puff;
  const ribs = off(chest, 0, 0.13, 0.005);
  const upper = lathe([[0.145, -0.04], [0.16, 0.05], [0.175, 0.13], [0.18, 0.2], [0.165, 0.25], [0.12, 0.285], [0.06, 0.3], [0.001, 0.305]], chest, 'chest',
    chestW / 0.18, chestD / 0.18 * 1.05, () => torsoC);
  { const pos = upper.attributes.position, colAttr = upper.attributes.color, pick = (x, y, z, c) => {
    if (outer && !CLOSED_OUTER.has(D.outer.type) && Math.abs(x) < 0.045 * k && z > ribs.z) return top;          // open jacket shows the top
    if (D.top.type === 'graphic_tee' && !outer && z > ribs.z + chestD * 0.6 * k && Math.abs(x) < 0.07 * k && y > ribs.y - 0.08 * k && y < ribs.y + 0.05 * k) return C(top.getHSL({}).l > 0.5 ? '#9b2226' : '#e6c15a');
    if (D.top.type === 'jersey' && !outer && Math.abs(x) > chestW * 0.75 * k) return C('#efefea');
    if (D.outer?.type === 'flannel' && (Math.floor(x / k * 18) + Math.floor(y / k * 18)) % 2) return mix(outer, C('#141414'), 0.45);
    if (D.outer?.type === 'puffer' && Math.floor((y - ribs.y) / k / 0.06) % 2) return mix(outer, C('#000'), 0.15);
    if (D.top.type === 'ribbed_tank' && !outer && Math.abs(x) > chestW * 0.62 * k && y > ribs.y + 0.03 * k) return skin;
    return c;
  };
    for (let i = 0; i < pos.count; i++) { const c = pick(pos.getX(i), pos.getY(i), pos.getZ(i), torsoC); colAttr.setXYZ(i, c.r, c.g, c.b); } }
  if (m > 0.6 && shirtless) for (const s of [-1, 1]) blob(off(ribs, s * 0.065, 0.06, chestD * 0.55), 0.07, 0.05, 0.04, 'chest', skin);
  // trapezius + neck
  blob(off(chest, 0, 0.27, -0.01), chestW * 0.62, 0.05 + 0.02 * m, 0.07, 'chest', D.outer?.type === 'pullover_hoodie' ? outer : D.top.type === 'ribbed_tank' || D.top.type === 'jersey' || shirtless ? skin : torsoC);
  if (D.outer?.type === 'pullover_hoodie' || D.outer?.type === 'zip_hoodie') blob(off(chest, 0, 0.29, -0.07), 0.12, 0.06, 0.07, 'chest', outer);   // hood
  limb(off(head, 0, -0.06, 0), off(head, 0, 0.06, 0.005), 0.058 * (1 + 0.35 * m), 0.052, 'head', skin, { caps: false });

  // ---- head (built at real size; the head bone is not scaled for these bodies)
  const hc = off(head, 0, 0.135, 0.008);
  blob(hc, 0.09, 0.12, 0.105, 'head', skin);
  blob(off(head, 0, 0.065, 0.03), 0.072 + 0.006 * w, 0.06, 0.078, 'head', skin);                                  // jaw
  for (const s of [-1, 1]) blob(off(hc, s * 0.082, -0.005, -0.005), 0.012, 0.026, 0.018, 'head', skin);             // ears
  const fz = hc.z + 0.096 * k;
  if (D.signature === 'xo') for (const s of [-1, 1]) blob(off(hc, s * 0.092, -0.03, 0.002), 0.008, 0.008, 0.008, 'head', C('#f4f6fb'));   // diamond studs
  for (const s of [-1, 1]) {
    blob(new THREE.Vector3(hc.x + s * 0.034 * k, hc.y + 0.012 * k, fz - 0.004 * k), 0.016, 0.009, 0.006, 'head', C('#e9e4da'));
    blob(new THREE.Vector3(hc.x + s * 0.034 * k, hc.y + 0.012 * k, fz + 0.0005 * k), 0.0075, 0.0075, 0.004, 'head', C(D.eye));
    box(new THREE.Vector3(hc.x + s * 0.035 * k, hc.y + 0.033 * k, fz - 0.004 * k), 0.034, D.signature === 'xo' ? 0.012 : 0.008, 0.01, 'head', D.hair.style === 'grey_short' ? hairC : C('#141010'), new THREE.Euler(0, 0, s * (D.signature === 'xo' ? 0.32 : -0.12)));
  }
  blob(new THREE.Vector3(hc.x, hc.y - 0.012 * k, fz + 0.004 * k), 0.017, 0.026, 0.02, 'head', mix(skin, C('#000'), 0.12));   // nose
  blob(new THREE.Vector3(hc.x, hc.y - 0.06 * k, fz - 0.012 * k), 0.026, 0.009, 0.012, 'head', mix(skin, C('#5a2320'), 0.45)); // lips

  // facial hair
  const f = D.facial;
  if (f === 'full_beard' || f === 'short_beard') blob(off(head, 0, 0.055, 0.037), 0.077, f === 'full_beard' ? 0.066 : 0.055, 0.082, 'head', hairC, { theta0: Math.PI * 0.42, phi: Math.PI * 0.58 });
  if (f === 'stubble') blob(off(head, 0, 0.062, 0.031), 0.0735, 0.06, 0.079, 'head', mix(skin, hairC, 0.45), { theta0: Math.PI * 0.45, phi: Math.PI * 0.55 });
  if (f === 'goatee') blob(new THREE.Vector3(hc.x, hc.y - 0.09 * k, fz - 0.02 * k), 0.028, 0.032, 0.02, 'head', hairC);
  if (f === 'chin_strap') blob(off(head, 0, 0.05, 0.035), 0.076, 0.058, 0.081, 'head', hairC, { theta0: Math.PI * 0.62, phi: Math.PI * 0.38 });
  if (f === 'mustache' || f === 'goatee' || f === 'full_beard' || f === 'short_beard') box(new THREE.Vector3(hc.x, hc.y - 0.045 * k, fz - 0.002 * k), 0.05, 0.011, 0.012, 'head', hairC);

  // hair
  const s = D.hair.style, tilt = new THREE.Euler(-0.5, 0, 0);
  const shell = (scale, phi, color = hairC) => blob(off(hc, 0, 0.004, -0.004), 0.087 * scale, 0.117 * scale, 0.104 * scale, 'head', color, { rot: tilt, phi });
  const pattern = (fn) => (pos, i, c) => fn(pos.getX(i) / k, pos.getY(i) / k, pos.getZ(i) / k) ? c : mix(c, skin, 0.5);
  if (['buzz', 'low_taper_fade', 'grey_short', 'slick_back', 'high_top', 'afro', 'twists', 'short_dreads', 'curly_top', 'shoulder_dreads', 'long_locs'].includes(s)) shell(1.015, Math.PI * 0.52);
  if (s === 'low_taper_fade') shell(1.008, Math.PI * 0.62, mix(hairC, skin, 0.55));
  if (s === 'waves') blob(off(hc, 0, 0.004, -0.004), 0.088, 0.118, 0.105, 'head', hairC, { rot: tilt, phi: Math.PI * 0.55, extra: pattern((x, y, z) => Math.sin(y * 260 + Math.atan2(x, z) * 5) > -0.2) });
  if (s === 'cornrows' || s === 'braids_pony') blob(off(hc, 0, 0.004, -0.004), 0.088, 0.118, 0.105, 'head', hairC, { rot: tilt, phi: Math.PI * 0.56, extra: pattern((x) => Math.floor((x + 1) * 320) % 2 === 0) });
  if (s === 'high_top') limb(off(hc, 0, 0.09, -0.01), off(hc, 0, 0.19, -0.01), 0.078, 0.082, 'head', hairC, { caps: false, seg: 18 }), blob(off(hc, 0, 0.19, -0.01), 0.082, 0.01, 0.082, 'head', hairC);
  if (s === 'afro') blob(off(hc, 0, 0.045, -0.02), 0.125, 0.12, 0.13, 'head', hairC, { seg: 18 });
  if (s === 'twists' || s === 'short_dreads' || s === 'curly_top') for (let a = 0; a < 40; a++) {
    const th = a * 2.39996, ph = 0.2 + (a / 40) * 1.05;
    const x = Math.sin(th) * Math.sin(ph), y = Math.cos(ph), z = Math.cos(th) * Math.sin(ph);
    if (z > 0.55 && y < 0.6) continue;
    blob(off(hc, x * 0.09, y * 0.118 + 0.01, z * 0.1 - 0.012), 0.021, s === 'curly_top' ? 0.021 : 0.03, 0.021, 'head', hairC, { seg: 6 });
  }
  if (s === 'shoulder_dreads' || s === 'long_locs') {
    const len = s === 'long_locs' ? 0.36 : 0.24;
    for (let a = 0; a < 24; a++) {
      const th = Math.PI * 0.38 + (a / 23) * Math.PI * 1.24, x = Math.sin(th) * 0.088, z = Math.cos(th) * 0.098 - 0.01;
      limb(off(hc, x, 0.06, z), off(hc, x * 1.25, 0.06 - len, z * 1.25 - 0.02), 0.011, 0.009, 'head', hairC, { seg: 5, caps: false });
    }
  }
  if (s === 'braids_pony') limb(off(hc, 0, 0.04, -0.1), off(hc, 0, -0.2, -0.13), 0.022, 0.015, 'head', hairC, { seg: 6 });
  if (s === 'bun_wrap') { const wrap = C('#7a2f5a'); shell(1.06, Math.PI * 0.58, wrap); blob(off(hc, 0, 0.1, -0.06), 0.05, 0.045, 0.05, 'head', wrap); }

  // headwear
  if (D.head) {
    const hcC = C(D.head.color), t = D.head.type;
    if (t === 'knit_beanie') { blob(off(hc, 0, 0.012, -0.006), 0.094, 0.135, 0.11, 'head', hcC, { phi: Math.PI * 0.5 }); limb(off(hc, 0, 0.0, -0.006), off(hc, 0, 0.03, -0.006), 0.097, 0.097, 'head', mix(hcC, C('#000'), 0.12), { caps: false, sz: 1.13 }); }
    if (t === 'fitted_cap' || t === 'snapback' || t === 'bucket_hat') {
      blob(off(hc, 0, 0.022, -0.006), 0.092, 0.11, 0.108, 'head', hcC, { phi: Math.PI * 0.5 });
      if (t === 'bucket_hat') limb(off(hc, 0, 0.02, -0.006), off(hc, 0, 0.03, -0.006), 0.14, 0.12, 'head', hcC, { caps: false, sz: 1.05 });
      else box(off(hc, 0, 0.03, 0.135), 0.17, 0.012, 0.09, 'head', hcC, new THREE.Euler(t === 'snapback' ? 0 : 0.12, 0, 0));
    }
    if (t === 'durag') { blob(off(hc, 0, 0.008, -0.004), 0.09, 0.121, 0.107, 'head', hcC, { rot: tilt, phi: Math.PI * 0.6 }); box(off(hc, 0, -0.1, -0.115), 0.07, 0.2, 0.01, 'head', hcC, new THREE.Euler(0.2, 0, 0)); }
  }
  if (D.eyewear) {
    const t = D.eyewear.type, ey = hc.y + 0.012 * k, ez = fz + 0.012 * k;
    if (t === 'square_shades') box(new THREE.Vector3(hc.x, ey, ez), 0.135, 0.032, 0.012, 'head', C('#0b0b0d'));
    else for (const sx of [-1, 1]) blob(new THREE.Vector3(hc.x + sx * 0.034 * k, ey, ez), 0.022, 0.02, 0.006, 'head', t === 'round_shades' ? C('#141418') : C('#cfd6dc'));
  }
  if (D.signature === 'xo') {
    decal(off(hc, 0.03, 0.06, 0.106), 0.07, 0.045, [0.5, 0.5, 1, 1], 'head', -0.25);                       // XO on the beanie cuff
    decal(off(chest, 0, 0.12, chestD + 0.006), 0.27, 0.19, [0, 0, 0.5, 1], 'chest');                           // drippy XO print
    decal(off(hips, 0, belt, 0.152 * (0.74 + 0.3 * w) * puff + 0.006), 0.07, 0.03, [0.5, 0, 1, 0.5], 'hips');   // XO buckle
    for (const sx of [-1, 1]) limb(off(chest, sx * 0.03, 0.26, chestD * 0.9), off(chest, sx * 0.032, 0.14, chestD + 0.006), 0.004, 0.004, 'chest', C('#d9d9d9'), { seg: 5 });
    const wc = new THREE.TorusGeometry(0.07 * k, 0.006 * k, 5, 18, Math.PI); wc.applyQuaternion(new THREE.Quaternion().setFromEuler(new THREE.Euler(0, 0.6, Math.PI)));
    const at = off(hips, 0.1, belt - 0.03, 0.07); wc.translate(at.x, at.y, at.z); add(wc, 'hips', C('#cfd3d8'));     // wallet chain
  }
  // chain(s)
  if (D.neck) {
    const gold = C(D.neck.color), t = D.neck.type;
    const ring = (r, tube, dy) => { const g = new THREE.TorusGeometry(r * k, tube * k, 6, 32); g.scale(1, 1.25, 1); g.applyQuaternion(new THREE.Quaternion().setFromEuler(new THREE.Euler(Math.PI / 2 - 0.5, 0, 0))); const c = off(chest, 0, 0.27 + dy, 0.045); g.translate(c.x, c.y, c.z); add(g, 'chest', gold); };
    if (t === 'layered_chains') { ring(0.075, 0.006, 0); ring(0.092, 0.005, -0.03); }
    else ring(0.08, t === 'cuban_link' ? 0.012 : 0.008, -0.01);
    if (D.signature === 'xo') decal(off(chest, 0, 0.19, chestD + 0.02), 0.06, 0.035, [0.5, 0.5, 1, 1], 'chest');
    if (t === 'magnolia_pendant') blob(off(chest, 0, 0.17, chestD + 0.012), 0.02, 0.026, 0.008, 'chest', gold);
  }

  // ---- arms
  for (const side of ['l', 'r']) {
    const sh0 = P('upperarm' + side), el = P('lowerarm' + side), wr = P('wrist' + side), ha = P('hand' + side);
    const sleeveUp = outer || SHORT_SLEEVE.has(D.top.type) || LONG_SLEEVE.has(D.top.type) ? (outer || top) : skin;
    const sleeveLow = outer || LONG_SLEEVE.has(D.top.type) ? (outer || top) : skin;
    const varsity = D.outer?.type === 'varsity' ? C('#e8dcc1') : null;
    const ua = (0.052 + 0.03 * m + 0.01 * w) * puff, fa = (0.043 + 0.018 * m) * puff;
    blob(off(sh0, 0, 0.0, 0), ua * 1.25, ua * 1.1, ua * 1.15, 'upperarm' + side, varsity || (D.top.type === 'ribbed_tank' || D.top.type === 'jersey' ? (outer || skin) : sleeveUp));   // deltoid
    const mid = sh0.clone().lerp(el, 0.55);
    limb(sh0, mid, ua, ua * 0.95, 'upperarm' + side, varsity || sleeveUp, { caps: false });
    limb(mid, el, ua * 0.95, fa * 1.05, 'upperarm' + side, varsity || (sleeveUp !== skin && SHORT_SLEEVE.has(D.top.type) && !outer ? skin : sleeveUp === skin ? skin : (outer || top)), { caps: false });
    blob(el, fa * 1.05, fa * 1.05, fa * 1.05, 'lowerarm' + side, varsity || sleeveLow);
    limb(el, wr, fa * 1.05, fa * 0.72, 'lowerarm' + side, varsity || sleeveLow, { caps: false });
    const dir = ha.clone().sub(wr).normalize();
    const handC = D.wraps ? C('#efefea') : skin;
    blob(wr, fa * 0.72, fa * 0.72, fa * 0.72, 'wrist' + side, handC);
    const hcn = ha.clone().add(dir.clone().multiplyScalar(0.035 * k));
    limb(wr, hcn, 0.03, 0.036, 'hand' + side, handC, { sz: 0.55, seg: 10 });
    blob(hcn, 0.04, 0.04, 0.028, 'hand' + side, handC, { seg: 10 });                                                  // fist / fingers
    if (D.watch && side === 'l') { const g = new THREE.TorusGeometry(0.036 * k, 0.008 * k, 6, 16); g.applyQuaternion(new THREE.Quaternion().setFromUnitVectors(new THREE.Vector3(0, 0, 1), dir)); g.translate(wr.x, wr.y, wr.z); add(g, 'wrist' + side, C(D.watch)); }
  }

  // ---- legs
  const bag = BAGGY[D.bottoms.type] || 1.05, shorts = SHORTS.has(D.bottoms.type);
  for (const side of ['l', 'r']) {
    const hp = P('upperleg' + side), kn = P('lowerleg' + side), an = P('foot' + side), toe = P('toes' + side);
    const th = (0.08 + 0.022 * m + 0.018 * w) * bag, ca = 0.058 + 0.012 * m;
    limb(hp, kn, th, th * 0.72, 'upperleg' + side, pants, { caps: false });
    blob(kn, th * 0.72, th * 0.72, th * 0.72, 'upperleg' + side, pants);
    if (D.bottoms.type === 'cargo_pants' && D.signature === 'xo') for (const f of [0.55, 0.3]) { const at = kn.clone().lerp(hp, f), r = th * (0.72 + 0.28 * f); box(at.add(new THREE.Vector3((side === 'l' ? 1 : -1) * r * k, 0, 0.01 * k)), 0.022, 0.12, 0.1, 'upperleg' + side, mix(pants, C('#2a2a2a'), 0.45)); }
    else if (D.bottoms.type === 'cargo_pants') blob(hp.clone().lerp(kn, 0.5).add(new THREE.Vector3((side === 'l' ? 1 : -1) * th * 0.95 * k, 0, 0)), 0.02, 0.06, 0.05, 'upperleg' + side, mix(pants, C('#000'), 0.2));
    const knC = shorts ? skin : pants;
    const shortsEnd = shorts ? kn.clone().lerp(an, D.bottoms.type === 'ball_shorts' ? 0.2 : 0.05) : null;
    if (shorts) limb(kn, shortsEnd, th * 0.74, th * 0.7, 'lowerleg' + side, pants, { caps: false });
    limb(kn, an, (shorts ? ca * 1.05 : Math.max(ca * 1.05, th * 0.7)), shorts ? ca * 0.6 : Math.max(ca * 0.75, 0.06 * bag), 'lowerleg' + side, knC, { caps: true });
    if (D.signature === 'xo') for (const f of [0.84, 0.93]) blob(kn.clone().lerp(an, f), 0.074, 0.022, 0.074, 'lowerleg' + side, mix(pants, C('#000'), f > 0.9 ? 0.2 : 0));   // stacked hems
    if (D.signature === 'xo') box(kn.clone().lerp(an, 0.3).add(new THREE.Vector3((side === 'l' ? 1 : -1) * 0.068 * k, 0, 0.01 * k)), 0.02, 0.1, 0.085, 'lowerleg' + side, mix(pants, C('#2a2a2a'), 0.45));
    // shoes
    const fwd = toe.clone().sub(an); fwd.y = 0; fwd.normalize();
    const heel = an.clone().add(fwd.clone().multiplyScalar(-0.045 * k)); heel.y = 0.045 * k;
    const tip = toe.clone().add(fwd.clone().multiplyScalar(0.07 * k)); tip.y = 0.04 * k;
    const shoeCtr = heel.clone().lerp(tip, 0.5), len = heel.distanceTo(tip) / k;
    const rot = new THREE.Euler(0, Math.atan2(fwd.x, fwd.z), 0);
    const big = D.shoes.type === 'work_boots' || D.shoes.type === 'court_hightop' ? 1.1 : 1;
    const twoTone = D.signature === 'xo' ? (pos, i, c) => { const d = (pos.getX(i) - shoeCtr.x) * fwd.x + (pos.getZ(i) - shoeCtr.z) * fwd.z, r = d / (len / 2 * k);
      return r > 0.45 || r < -0.55 || pos.getY(i) > shoeCtr.y + 0.025 * k ? C('#111214') : C('#f2f0ea'); } : null;   // black toe, heel and collar; white panels
    blob(shoeCtr, 0.05 * big, 0.045 * big, len / 2, 'foot' + side, D.shoes.type === 'slides' ? skin : shoe, { rot, extra: twoTone });
    blob(shoeCtr.clone().setY(0.012 * k), 0.054 * big, 0.013, len / 2 + 0.006, 'foot' + side, sole, { rot });
    if (D.shoes.type === 'slides') blob(shoeCtr.clone().add(fwd.clone().multiplyScalar(0.02 * k)).setY(0.05 * k), 0.05, 0.025, 0.04, 'foot' + side, shoe, { rot });
    if (HIGH_SHOES.has(D.shoes.type)) limb(an.clone().setY(0.05 * k), an.clone().setY(0.15 * k), 0.06 * big, 0.058 * big, 'lowerleg' + side, D.shoes.type === 'work_boots' ? mix(shoe, C('#000'), 0.12) : D.signature === 'xo' ? C('#111214') : shoe, { caps: false });
  }
  const geo = mergeGeometries(parts, false);
  geo.computeVertexNormals();
  geo.userData.decals = decals.length ? mergeGeometries(decals, false) : null;
  return geo;
}
