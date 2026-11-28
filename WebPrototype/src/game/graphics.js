// Renderer, physical sky, image-based lighting, post-processing (bloom + AA), quality presets and time-of-day lighting.
import * as THREE from 'three';
import { Sky } from 'three/examples/jsm/objects/Sky.js';
import { EXRLoader } from 'three/examples/jsm/loaders/EXRLoader.js';
import { EffectComposer } from 'three/examples/jsm/postprocessing/EffectComposer.js';
import { RenderPass } from 'three/examples/jsm/postprocessing/RenderPass.js';
import { UnrealBloomPass } from 'three/examples/jsm/postprocessing/UnrealBloomPass.js';
import { OutputPass } from 'three/examples/jsm/postprocessing/OutputPass.js';
import { ShaderPass } from 'three/examples/jsm/postprocessing/ShaderPass.js';
import { nightMaterials } from './world3d.js';

export const QUALITY = {
  high: { pixelRatio: 2, shadows: 2048, bloom: true, label: 'High' },
  medium: { pixelRatio: 1.5, shadows: 1024, bloom: true, label: 'Medium' },
  low: { pixelRatio: 1, shadows: 0, bloom: false, label: 'Low' }
};

export function createGraphics(container, quality) {
  const renderer = new THREE.WebGLRenderer({ antialias: false, powerPreference: 'high-performance' });
  renderer.outputColorSpace = THREE.SRGBColorSpace;
  renderer.toneMapping = THREE.ACESFilmicToneMapping; renderer.toneMappingExposure = 0.9;
  renderer.shadowMap.type = THREE.PCFSoftShadowMap;
  container.appendChild(renderer.domElement);
  const scene = new THREE.Scene();
  const camera = new THREE.PerspectiveCamera(58, 1, 0.1, 1200);

  const sky = new Sky(); sky.scale.setScalar(4000); scene.add(sky);
  const su = sky.material.uniforms; su.turbidity.value = 9; su.rayleigh.value = 0.7; su.mieCoefficient.value = 0.0025; su.mieDirectionalG.value = 0.8;
  const hemi = new THREE.HemisphereLight(0xbcd3ff, 0x4a4036, 0.35); scene.add(hemi);
  const sun = new THREE.DirectionalLight(0xfff0dc, 2.6); sun.castShadow = true;
  Object.assign(sun.shadow.camera, { left: -55, right: 55, top: 55, bottom: -55, near: 1, far: 260 }); sun.shadow.bias = -0.0004; sun.shadow.normalBias = 0.03;
  scene.add(sun, sun.target);
  scene.fog = new THREE.FogExp2(0xa9a28f, 0.0022);

  // Image-based lighting from the CC0 Poly Haven map (falls back to plain lights if it can't load).
  const pmrem = new THREE.PMREMGenerator(renderer);
  let envTex = null;
  new EXRLoader().load('assets/env/city.exr', (t) => { t.mapping = THREE.EquirectangularReflectionMapping; envTex = pmrem.fromEquirectangular(t).texture; scene.environment = envTex; t.dispose(); }, undefined, () => {});

  const composer = new EffectComposer(renderer, new THREE.WebGLRenderTarget(1, 1, { type: THREE.HalfFloatType, samples: 4 }));
  composer.addPass(new RenderPass(scene, camera));
  const bloom = new UnrealBloomPass(new THREE.Vector2(256, 256), 0.35, 0.55, 0.88); composer.addPass(bloom);
  composer.addPass(new OutputPass());
  // Street-fight grade (after tone mapping): muted colour, crushed blacks, olive shadows, warm sodium highlights,
  // vignette and film grain. `fight` pushes it harder while a fight is on.
  const grade = new ShaderPass({
    uniforms: { tDiffuse: { value: null }, time: { value: 0 }, fight: { value: 0 }, hurt: { value: 0 } },
    vertexShader: 'varying vec2 vUv; void main(){ vUv = uv; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0); }',
    fragmentShader: `uniform sampler2D tDiffuse; uniform float time, fight, hurt; varying vec2 vUv;
      float rnd(vec2 p){ return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
      void main(){
        vec3 c = texture2D(tDiffuse, vUv).rgb;
        float l = dot(c, vec3(0.299, 0.587, 0.114));
        c = mix(vec3(l), c, 0.72 - 0.12 * fight);                       // desaturate
        c = (c - 0.5) * (1.14 + 0.1 * fight) + 0.5 - 0.025;              // contrast, crushed blacks
        c *= mix(vec3(0.86, 0.94, 0.84), vec3(1.1, 1.0, 0.84), smoothstep(0.15, 0.85, l));   // olive shadows, amber highlights
        vec2 d = vUv - 0.5; float v = smoothstep(0.85, 0.25 - 0.08 * fight, length(d * vec2(1.15, 1.0)));
        c *= mix(0.42, 1.0, v);                                          // vignette
        c = mix(c, vec3(0.55, 0.02, 0.02), hurt * (1.0 - v) * 0.8);      // red edges when you get hit
        c += (rnd(vUv * 731.0 + time) - 0.5) * (0.05 + 0.03 * fight);    // grain
        gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
      }`
  });
  composer.addPass(grade);

  const g = { renderer, scene, camera, sun, hemi, sky, composer, bloom, grade, quality: null, dayFactor: 1, fightMood: 0 };
  g.setQuality = (q) => {
    g.quality = QUALITY[q] ? q : 'medium'; const Q = QUALITY[g.quality];
    renderer.setPixelRatio(Math.min(devicePixelRatio, Q.pixelRatio));
    renderer.shadowMap.enabled = Q.shadows > 0; sun.castShadow = Q.shadows > 0;
    if (Q.shadows) { sun.shadow.mapSize.set(Q.shadows, Q.shadows); sun.shadow.map?.dispose(); sun.shadow.map = null; }
    bloom.enabled = Q.bloom; g.resize();
    scene.traverse((o) => { if (o.material) [].concat(o.material).forEach((m) => (m.needsUpdate = true)); });
  };
  g.resize = () => {
    const w = container.clientWidth, h = container.clientHeight;
    renderer.setSize(w, h); composer.setSize(w, h); composer.setPixelRatio(renderer.getPixelRatio());
    bloom.resolution.set(w / 2, h / 2); camera.aspect = w / h; camera.updateProjectionMatrix();
  };
  addEventListener('resize', g.resize);
  g.setQuality(quality);

  const sunDir = new THREE.Vector3(), night = new THREE.Color(0x0b1120), dusk = new THREE.Color(0xd98a5a), day = new THREE.Color(0xa9a28f);
  /** Moves the sun with the in-game hour and blends sky, fog, light, exposure, bloom and emissive night lighting. */
  g.setTime = (hour, focusX, focusZ) => {
    const t = (hour - 6) / 14; // sunrise ~6:00, sunset ~20:00 (Southern summer)
    const elev = Math.sin(Math.PI * t) * 64, az = 100 + t * 160; // degrees
    const phi = THREE.MathUtils.degToRad(90 - elev), theta = THREE.MathUtils.degToRad(az);
    sunDir.setFromSphericalCoords(1, phi, theta);
    su.sunPosition.value.copy(sunDir);
    const dayF = THREE.MathUtils.clamp((elev + 4) / 18, 0, 1); g.dayFactor = dayF;
    const duskF = THREE.MathUtils.clamp(1 - Math.abs(elev - 6) / 12, 0, 1) * (elev > -6 ? 1 : 0);
    sky.visible = dayF > 0.02 || duskF > 0.05;
    scene.background = dayF < 0.05 ? night.clone().lerp(dusk, duskF * 0.3) : null;
    scene.fog.color.copy(night).lerp(day, dayF).lerp(dusk, duskF * 0.5).lerp(new THREE.Color(0x17140f), g.fightMood * 0.85);
    scene.fog.density = 0.0022 + (1 - dayF) * 0.0018 + g.fightMood * 0.012;
    const lightDir = elev > 2 ? sunDir : new THREE.Vector3(-0.3, 0.8, 0.4).normalize(); // moonlight at night
    sun.position.set(focusX + lightDir.x * 120, lightDir.y * 120, focusZ + lightDir.z * 120); sun.target.position.set(focusX, 0, focusZ);
    sun.intensity = (0.55 + dayF * 2.1) * (1 - 0.55 * g.fightMood); sun.color.set(dayF > 0.3 ? 0xfff0dc : 0x9fb4ff).lerp(new THREE.Color(0xffb27a), duskF * 0.7);
    hemi.intensity = (0.32 + dayF * 0.16) * (1 - 0.5 * g.fightMood);
    scene.environment = dayF > 0.15 ? envTex : null; // city reflections by day; dark streets at night
    // The physical sky is very bright near the horizon: keep exposure and bloom low while it's visible.
    renderer.toneMappingExposure = sky.visible ? 0.52 + dayF * 0.2 : 1.25;
    bloom.strength = sky.visible ? 0.18 + (1 - dayF) * 0.15 : 0.85;
    bloom.threshold = sky.visible ? 0.95 : 0.8;
    const lit = 1 - dayF;
    for (const n of nightMaterials) {
      if (n.opacityOnly) n.mat.opacity = n.base * lit;
      else n.mat.emissiveIntensity = Math.max(n.min || 0, n.base * lit);
    }
  };
  g.render = () => {
    grade.uniforms.time.value = (performance.now() / 1000) % 100;
    grade.uniforms.fight.value = g.fightMood;
    if (QUALITY[g.quality].bloom) composer.render(); else renderer.render(scene, camera);
  };
  return g;
}
