// Character designs: turns the shared appearance catalog (Assets/_Project/Data/Appearance/appearance_catalog.json, the
// same looks Unity and Unreal use) into what characters.js draws. Also makes seeded random looks for crowds.

const strip = (id, p) => (id ? id.replace(p, '') : null);

export function makeLooks(catalog) {
  const hex = (list, id, fallback) => (list.find((x) => x.Id === id) || {}).Hex || fallback;
  const fab = (id) => hex(catalog.FabricColors, id, '#808080');
  const fromLook = (L) => {
    const o = L.Outfit || {}, item = (slot) => o[slot] && { type: strip(o[slot].ItemId, 'cloth.'), color: fab(o[slot].Colorway) };
    const wrist = item('Wrist');
    return {
      height: Math.max(0.85, Math.min(1.12, (L.Body?.HeightCm || 180) / 180)),
      skin: hex(catalog.SkinTones, L.SkinTone, '#6b4a35'),
      eye: hex(catalog.EyeColors, L.EyeColor, '#2a170e'),
      hair: { style: strip(L.Hair, 'hair.') || 'bald', color: hex(catalog.HairColors, L.HairColor, '#121010') },
      facial: L.FacialHair && L.FacialHair !== 'facial.clean' ? strip(L.FacialHair, 'facial.') : null,
      top: item('Top') || { type: 'none', color: '#000' },
      outer: item('Outerwear'),
      bottoms: item('Bottoms') || { type: 'slim_jeans', color: fab('fab.denim') },
      shoes: item('Shoes') || { type: 'court_hightop', color: fab('fab.white') },
      head: item('Head'),
      neck: item('Neck'),
      eyewear: item('Eyewear'),
      watch: wrist && wrist.type === 'gold_watch' ? wrist.color : null,
      wraps: !!(wrist && wrist.type === 'hand_wraps'),
      signature: L.Signature || null,
      build: { muscle: L.Body?.Muscle ?? 0.5, weight: L.Body?.Weight ?? 0.4, shoulder: L.Body?.ShoulderWidth ?? 0.5 }
    };
  };
  const designs = {};
  for (const [id, L] of Object.entries(catalog.Looks || {})) designs[id] = fromLook(L);

  // Seeded crowd looks built from the catalog's own pieces (streetwear only, no two alike in a row).
  const bySlot = (slot) => catalog.Clothing.filter((c) => c.Slot === slot);
  const random = (seed) => {
    let s = (seed * 2654435761) >>> 0; const r = () => ((s = (s * 1664525 + 1013904223) >>> 0) / 4294967296);
    const pick = (a) => a[Math.floor(r() * a.length)];
    const piece = (slot, chance = 1) => { if (r() > chance) return null; const c = pick(bySlot(slot)); return { type: strip(c.Id, 'cloth.'), color: fab(pick(c.Colorways || ['fab.black'])) }; };
    const top = piece('Top'); if (top.type === 'button_down' || top.type === 'polo') top.type = 'plain_tee';
    const bottoms = piece('Bottoms'); if (bottoms.type === 'fight_shorts' || bottoms.type === 'slacks') bottoms.type = 'cargo_pants';
    const shoes = piece('Shoes'); if (shoes.type === 'fight_shoes' || shoes.type === 'dress_shoes') shoes.type = 'work_boots';
    return {
      height: 0.92 + r() * 0.16, skin: pick(catalog.SkinTones.slice(0, 8)).Hex, eye: '#2a170e',
      hair: { style: pick(['bald', 'buzz', 'low_taper_fade', 'waves', 'cornrows', 'twists', 'short_dreads', 'afro', 'high_top']), color: pick(catalog.HairColors.slice(0, 3)).Hex },
      facial: pick([null, null, 'goatee', 'full_beard', 'short_beard', 'stubble', 'chin_strap']),
      top, outer: piece('Outerwear', 0.35), bottoms, shoes, head: piece('Head', 0.35), neck: piece('Neck', 0.3), eyewear: null, watch: null, wraps: false,
      build: { muscle: r(), weight: r() * 0.8, shoulder: 0.3 + r() * 0.6 }
    };
  };
  return { designs, forNpc: (id) => designs[id === 'player' ? 'look.player.default' : 'look.' + String(id).replace('npc.', '')], random };
}
