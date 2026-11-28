// Animated people: KayKit's CC0 mannequin + CC0 animation clips, dressed per character with skin/shirt/pants colours.
import * as THREE from 'three';
import { GLTFLoader } from 'three/examples/jsm/loaders/GLTFLoader.js';
import { clone as cloneSkinned } from 'three/examples/jsm/utils/SkeletonUtils.js';
import { buildBodyGeometry } from './bodybuilder.js';

const FILES = {
  body: 'assets/characters/Mannequin_Medium.glb',
  anims: ['assets/animations/Rig_Medium_General.glb', 'assets/animations/Rig_Medium_MovementBasic.glb',
    'assets/animations/Rig_Medium_MovementAdvanced.glb', 'assets/animations/Rig_Medium_CombatMelee.glb']
};
const HEIGHT = 1.8;
let lib = null;

// KayKit's mannequin is a chibi (head = half its height, legs a quarter). We re-proportion it once, at load, into an
// adult build: legs stretched, torso narrowed, head shrunk. Vertices and bind pose move together, so the CC0 clips
// still drive it. Then every character is dressed from the appearance catalog (src/game/looks.js).
const LEG_STRETCH = 2.05, BODY_SLIM = 0.84, LEG_IN = 0.7;   // KayKit stands wide; bring the legs under the hips
const LEG_BONES = new Set(['upperlegl', 'lowerlegl', 'footl', 'toesl', 'upperlegr', 'lowerlegr', 'footr', 'toesr']);

function retarget(scene) {
  scene.updateMatrixWorld(true);
  const meshes = []; scene.traverse((o) => o.isSkinnedMesh && meshes.push(o));
  const bones = meshes[0].skeleton.bones, B = Object.fromEntries(bones.map((b) => [b.name, b]));
  const wp = (o) => new THREE.Vector3().setFromMatrixPosition(o.matrixWorld);
  const hipY = wp(B['upperlegl']).y, ankleY = wp(B['footl']).y, d = (hipY - ankleY) * (LEG_STRETCH - 1);
  const shoulderX = Math.abs(wp(B['upperarml']).x), armShift = shoulderX * (1 - BODY_SLIM);
  const legY = (y) => (y <= ankleY ? y : y <= hipY ? ankleY + (y - ankleY) * LEG_STRETCH : y + d);
  const move = (v, bone) => {
    if (LEG_BONES.has(bone)) { v.y = legY(v.y); v.x *= LEG_IN; return; }
    v.y += d;
    if (/arm|wrist|hand/.test(bone)) v.x -= Math.sign(v.x) * armShift;
    else if (bone === 'chest' || bone === 'spine' || bone === 'hips') { v.x *= BODY_SLIM; v.z *= 0.92; }
  };
  // Vertices (by the bone that moves them most), in world bind space.
  const inv = new THREE.Matrix4(), v = new THREE.Vector3();
  for (const m of meshes) {
    const pos = m.geometry.attributes.position, si = m.geometry.attributes.skinIndex, sw = m.geometry.attributes.skinWeight;
    inv.copy(m.bindMatrix).invert();
    const dom = new Array(pos.count);
    for (let i = 0; i < pos.count; i++) {
      let best = -1, bi = 0; for (let k = 0; k < 4; k++) { const w = sw.getComponent(i, k); if (w > best) { best = w; bi = si.getComponent(i, k); } }
      dom[i] = m.skeleton.bones[bi].name;
      v.fromBufferAttribute(pos, i).applyMatrix4(m.bindMatrix); move(v, dom[i]); v.applyMatrix4(inv); pos.setXYZ(i, v.x, v.y, v.z);
    }
    pos.needsUpdate = true; m.geometry.computeBoundingBox(); m.geometry.computeBoundingSphere();
    m.geometry.userData.dom = dom;
  }
  // Bones: same move on their world position, then back to local transforms.
  const worldNew = new Map();
  for (const b of bones) { const M = b.matrixWorld.clone(), p = wp(b); if (b.name !== 'root') move(p, b.name); M.setPosition(p); worldNew.set(b, M); }
  const tmp = new THREE.Matrix4();
  for (const b of bones) {
    const parentM = worldNew.get(b.parent) || b.parent.matrixWorld;
    tmp.copy(parentM).invert().multiply(worldNew.get(b)); tmp.decompose(b.position, b.quaternion, b.scale);
  }
  scene.updateMatrixWorld(true);
  for (const m of meshes) m.skeleton.calculateInverses();
  const headY = wp(B.head).y;
  const hipsRest = B.hips.position.y, arm = wp(B['upperarml']), leg = wp(B['upperlegl']);
  return { d, hipsRest, hipsLow: hipsRest - d - 0.25, height: headY / (1 - 0.245 / 1.8),   // the built head reaches 0.245 m above the head bone ankleY, hipY: leg.y, legX: Math.abs(leg.x), legZ: leg.z,
    armY: arm.y, armZ: arm.z, chestTop: headY };
}

export async function loadCharacters(onProgress) {
  const loader = new GLTFLoader();
  const all = [FILES.body, ...FILES.anims];
  let done = 0;
  const results = await Promise.all(all.map((u) => loader.loadAsync(u).then((r) => { done++; onProgress?.(done / all.length); return r; })));
  const body = results[0].scene, info = retarget(body);
  const clips = new Map();
  for (const r of results.slice(1)) for (const c of r.animations) {
    if (c.name === 'T-Pose') continue;
    // Keep rotations; bone offsets come from the re-proportioned skeleton. The hips keep their motion, raised by the
    // longer legs when standing and not when lying down.
    c.tracks = c.tracks.filter((t) => !t.name.endsWith('.scale') && !t.name.startsWith('handslot') && (!t.name.endsWith('.position') || t.name === 'hips.position' || t.name === 'root.position'));
    const hp = c.tracks.find((t) => t.name === 'hips.position');
    if (hp) for (let i = 1; i < hp.values.length; i += 3) { const y = hp.values[i], k = THREE.MathUtils.clamp((y + info.d - info.hipsLow) / (info.hipsRest - info.hipsLow), 0, 1); hp.values[i] = y + info.d * k; }
    clips.set(c.name, c);
  }
  let src = null; body.traverse((o) => { if (o.isSkinnedMesh && !src) src = o; });
  lib = { body, clips, info, skeleton: src.skeleton, bindInverse: src.bindMatrix.clone().invert() };
  return lib;
}
export const charactersReady = () => !!lib;

/** A dressed, animated person. `design` comes from looks.js (catalog look → colours, build, hair, clothes). */
export function createCharacter(design) {
  const D = normalizeDesign(design);
  const root = new THREE.Group();
  const model = cloneSkinned(lib.body);
  model.scale.setScalar(HEIGHT / lib.info.height * D.height);
  // Swap KayKit's segmented mannequin for a smooth body built from the design, bound to the same skeleton.
  const old = []; model.traverse((o) => o.isSkinnedMesh && old.push(o));
  const ref = old[0], rig = ref.parent;
  const geo = buildBodyGeometry(lib.skeleton, D, lib.info.height).applyMatrix4(lib.bindInverse);
  const body = new THREE.SkinnedMesh(geo, new THREE.MeshStandardMaterial({ vertexColors: true, roughness: 0.72, metalness: 0 }));
  body.castShadow = true; body.frustumCulled = false;
  rig.add(body); body.bind(ref.skeleton, ref.bindMatrix);
  for (const o of old) o.parent.remove(o);
  if (geo.userData.decals) {
    const d = new THREE.SkinnedMesh(geo.userData.decals.applyMatrix4(lib.bindInverse), new THREE.MeshStandardMaterial({ map: decalAtlas(), transparent: true, alphaTest: 0.3, roughness: 0.8, polygonOffset: true, polygonOffsetFactor: -2 }));
    d.frustumCulled = false; rig.add(d); d.bind(ref.skeleton, ref.bindMatrix);
  }
  root.add(model);
  const mixer = new THREE.AnimationMixer(model);
  let current = null, currentName = '';
  const play = (name, { loop = true, fade = 0.15, timeScale = 1, restart = false } = {}) => {
    const clip = lib.clips.get(name);
    if (!clip) return;
    if (name === currentName && !restart) { if (current) current.timeScale = timeScale; return; }
    const next = mixer.clipAction(clip);
    next.reset(); next.setLoop(loop ? THREE.LoopRepeat : THREE.LoopOnce, Infinity); next.clampWhenFinished = !loop; next.timeScale = timeScale;
    next.enabled = true; next.setEffectiveWeight(1); next.play();
    if (current && current !== next) current.crossFadeTo(next, fade, false);
    current = next; currentName = name;
  };
  const duration = (name) => lib.clips.get(name)?.duration || 1;
  play('Idle_A');
  return { root, model, mixer, mats: { body: body.material }, play, duration, get anim() { return currentName; }, update: (dt) => mixer.update(dt) };
}

function normalizeDesign(d = {}) {
  return { height: 1, skin: '#6b4a35', eye: '#2a170e', hair: { style: 'buzz', color: '#121010' }, facial: null, top: { type: 'plain_tee', color: '#efefea' },
    outer: null, bottoms: { type: 'slim_jeans', color: '#3c5679' }, shoes: { type: 'court_hightop', color: '#efefea' }, head: null, neck: null, watch: null,
    eyewear: null, wraps: false, build: { muscle: 0.5, weight: 0.4, shoulder: 0.5 }, ...d };
}

// Prints and hardware for signature looks, drawn once: left half the drippy chest "XO" with a crown,
// top right the small "XO" mark (beanie, pendant), bottom right the belt buckle.
let atlas = null;
function decalAtlas() {
  if (atlas) return atlas;
  const c = document.createElement('canvas'); c.width = 512; c.height = 256; const x = c.getContext('2d');
  x.clearRect(0, 0, 512, 256); x.textAlign = 'center'; x.textBaseline = 'middle';
  x.fillStyle = '#e9e6df'; x.font = '900 150px Impact, "Arial Black", sans-serif'; x.fillText('XO', 128, 140);
  for (const [dx, len] of [[-70, 46], [-38, 70], [-6, 34], [30, 58], [70, 40], [92, 64]]) { x.fillRect(128 + dx, 190, 7, len); x.beginPath(); x.arc(131.5 + dx, 190 + len, 6, 0, Math.PI * 2); x.fill(); }
  x.strokeStyle = '#e9e6df'; x.lineWidth = 5; x.beginPath(); x.moveTo(40, 64); x.lineTo(52, 30); x.lineTo(66, 52); x.lineTo(80, 26); x.lineTo(92, 64); x.closePath(); x.stroke();
  x.font = '900 92px Impact, "Arial Black", sans-serif'; x.fillText('XO', 384, 66);
  x.fillStyle = '#c9cdd2'; x.fillRect(272, 140, 224, 96); x.fillStyle = '#2a2c30'; x.font = '900 80px Impact, "Arial Black", sans-serif'; x.fillText('XO', 384, 190);
  atlas = new THREE.CanvasTexture(c); atlas.colorSpace = THREE.SRGBColorSpace; atlas.anisotropy = 4;
  return atlas;
}

/** Picks a locomotion clip for a ground speed in m/s. */
export function locomotion(c, speed) {
  if (speed > 5.2) c.play('Running_A', { timeScale: speed / 6.2 });
  else if (speed > 0.25) c.play('Walking_A', { timeScale: Math.max(0.6, speed / 1.7) });
  else c.play('Idle_A');
}

/** Maps a fighter's simulation state to a clip, timing attacks to the move's real frame data. */
export function fightAnimation(c, f) {
  const S = f.state, m = f.move;
  const timed = (name, ticks) => c.play(name, { loop: false, fade: 0.06, timeScale: Math.min(3, Math.max(0.5, c.duration(name) / Math.max(0.15, ticks / 60))), restart: c.anim !== name || f.moveTick <= 1 });
  switch (S) {
    case 'Idle': return c.play('Melee_Unarmed_Idle');
    case 'Moving': return c.play('Walking_B', { timeScale: 1.1 });
    case 'Blocking': return c.play('Melee_Blocking');
    case 'BlockStun': return c.play('Melee_Block_Hit', { loop: false, fade: 0.05 });
    case 'Countering': return c.play('Melee_Block', { loop: false, fade: 0.05 });
    case 'Attacking': case 'Combo': case 'Finisher': {
      if (!m) return;
      const total = m.Startup + m.Active + m.Recovery;
      if (S === 'Finisher') return timed('Melee_1H_Attack_Jump_Chop', total);
      if (m.Kind === 'Kick' || m.Kind === 'GroundAttack') return timed('Melee_Unarmed_Attack_Kick', total);
      if (m.Kind === 'Grapple') return timed('Interact', total);
      if (m.Kind === 'Taunt') return c.play('Interact', { loop: false });
      if (m.Kind === 'Heavy' || m.Kind === 'Signature') return timed('Melee_1H_Attack_Chop', total);
      return timed('Melee_Unarmed_Attack_Punch_A', total);
    }
    case 'Throwing': return timed('Throw', f.move ? f.move.Startup + f.move.Active + f.move.Recovery : 30);
    case 'Grappling': return c.play('Melee_Block_Attack', { timeScale: 0.4 });
    case 'Grappled': case 'FinisherVictim': return c.play('Hit_B', { timeScale: 0.5 });
    case 'HitStun': return c.play(f.combo % 2 ? 'Hit_A' : 'Hit_B', { loop: false, fade: 0.04, restart: f.stateTicks <= 1 });
    case 'Stunned': return c.play('Hit_B', { timeScale: 0.35 });
    case 'Dodging': return c.play('Dodge_Backward', { loop: false, fade: 0.05, timeScale: 1.4 });
    case 'KnockedDown': return c.play('Death_A', { loop: false, fade: 0.08 });
    case 'Defeated': return c.play('Death_B', { loop: false, fade: 0.08 });
    case 'GettingUp': return c.play('Spawn_Ground', { loop: false, fade: 0.08, timeScale: 1.6 });
  }
}

/**
 * The player's own hero model (Meshy export: one static mesh, no rig, no textures). We colour it by body region
 * so it reads as the character: skin, white tank top, gold chain, olive cargo pants, white sneakers.
 * Faces +Z; returned group is 1.8 m tall with feet at y = 0.
 */
export async function loadHeroModel(url, colors = {}) {
  const { FBXLoader } = await import('three/examples/jsm/loaders/FBXLoader.js');
  const obj = await new FBXLoader().loadAsync(url);
  const C = { skin: '#4a2f20', shirt: '#eeeae2', chain: '#d4a83a', pants: '#5b5a3e', shoes: '#f2f2f0', soles: '#2a2a2a', ...colors };
  const col = Object.fromEntries(Object.entries(C).map(([k, v]) => [k, new THREE.Color(v)]));
  let mesh = null; obj.traverse((o) => { if (o.isMesh && !mesh) mesh = o; });
  obj.updateMatrixWorld(true);
  // Measure in the model's own world space: FBX nodes can carry scale/rotation (e.g. centimetres, Z-up).
  const bb = new THREE.Box3().setFromObject(obj), H = bb.max.y - bb.min.y, W = bb.max.x - bb.min.x, cx = (bb.max.x + bb.min.x) / 2;
  const zFront = bb.max.z, D = bb.max.z - bb.min.z;
  const geo = mesh.geometry, pos = geo.attributes.position, n = pos.count, colors3 = new Float32Array(n * 3), v = new THREE.Vector3();
  for (let i = 0; i < n; i++) {
    v.fromBufferAttribute(pos, i).applyMatrix4(mesh.matrixWorld);
    const y = (v.y - bb.min.y) / H, x = Math.abs(v.x - cx) / W, z = (zFront - v.z) / D;
    let c;
    if (y < 0.022) c = col.soles;
    else if (y < 0.075) c = col.shoes;
    else if (y < 0.47) c = x > 0.27 && y > 0.4 ? col.skin : col.pants;          // hands tucked in the pockets
    else if (y < 0.8) {
      const torso = x < 0.2 - Math.max(0, y - 0.7) * 0.6;                        // narrower near the straps
      const chain = y > 0.69 && y < 0.79 && x < 0.07 && z < 0.25;
      c = chain ? col.chain : torso ? col.shirt : col.skin;
    } else c = col.skin;
    colors3[i * 3] = c.r; colors3[i * 3 + 1] = c.g; colors3[i * 3 + 2] = c.b;
  }
  geo.setAttribute('color', new THREE.BufferAttribute(colors3, 3));
  mesh.material = new THREE.MeshStandardMaterial({ vertexColors: true, roughness: 0.72, metalness: 0.02 });
  mesh.castShadow = true; mesh.receiveShadow = true;
  const g = new THREE.Group(), s = 1.8 / H, inner = new THREE.Group();
  inner.add(obj); obj.position.set(-cx, -bb.min.y, -(bb.max.z + bb.min.z) / 2); inner.scale.setScalar(s);
  g.add(inner);
  return g;
}
