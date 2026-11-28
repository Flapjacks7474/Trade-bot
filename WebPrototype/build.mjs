// Bundles the browser version into a page plus its asset files (models, animations, lighting map).
import { build } from 'esbuild';
import { readFileSync, writeFileSync, mkdirSync, cpSync, rmSync } from 'node:fs';
import { gameData } from './build-data.mjs';

const out = await build({ entryPoints: ['src/game/main.js'], bundle: true, format: 'iife', minify: process.env.NOMIN ? false : true, write: false, target: ['es2020', 'safari15'], legalComments: 'none' });
const js = out.outputFiles[0].text.replace(/<\/script/gi, '<\\/script');
const data = JSON.stringify(gameData()).replace(/<\//g, '<\\/');
const page = readFileSync('page.html', 'utf8') + `\n<script>window.FFTS_DATA=${data};</script>\n<script>${js}</script>\n`;
mkdirSync('dist', { recursive: true });
writeFileSync('dist/fight-for-the-south.html', page);
cpSync('assets', 'dist/assets', { recursive: true });
// Local test copy with the same skeleton the artifact host adds.
writeFileSync('dist/local.html', `<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover"></head><body>${page}</body></html>`);

// Artifact copy. Artifact hosting serves only web file types (not .glb/.fbx/.exr), and a phone test showed separately
// published files did not load there, so the artifact page carries its models inline as base64 and a small fetch shim
// hands them to the loaders. The game code is unchanged; dist/fight-for-the-south.html + assets/ stays the plain build.
const ASSETS = ['characters/Mannequin_Medium.glb', 'characters/player.fbx', 'env/city.exr', 'animations/Rig_Medium_General.glb',
  'animations/Rig_Medium_MovementBasic.glb', 'animations/Rig_Medium_MovementAdvanced.glb', 'animations/Rig_Medium_CombatMelee.glb'];
rmSync('dist/artifact', { recursive: true, force: true });
mkdirSync('dist/artifact', { recursive: true });
const inline = '<script>window.FFTS_ASSETS={' + ASSETS.map((a) => JSON.stringify('assets/' + a) + ':"' + readFileSync('assets/' + a).toString('base64') + '"').join(',') + '};</script>\n';
const shim = `<script>(()=>{const f=window.fetch.bind(window),re=/assets\\/[^?#]+\\.(glb|fbx|exr)(?=$|[?#])/;window.fetch=(i,o)=>{const u=typeof i==='string'?i:i&&i.url||'';const m=u.match(re),d=m&&window.FFTS_ASSETS&&window.FFTS_ASSETS[m[0]];if(!d)return f(i,o);const b=atob(d),a=new Uint8Array(b.length);for(let k=0;k<b.length;k++)a[k]=b.charCodeAt(k);return Promise.resolve(new Response(a,{status:200,headers:{'Content-Type':'application/octet-stream'}}));};})();</script>\n`;
writeFileSync('dist/artifact/fight-for-the-south.html', inline + shim + page);
writeFileSync('dist/artifact/local.html', `<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover"></head><body>${inline}${shim}${page}</body></html>`);
console.log('built', (page.length / 1024).toFixed(0) + ' KB page + assets/');
