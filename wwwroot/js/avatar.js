/* Avatar animado do personagem: outfit do Tibia com addons e cores, andando no lugar, virado para o sul.
   Spec: docs/avatar-ux.md. As folhas vêm de tools/outfits-build.py (wwwroot/outfits/{looktype}.png + index.json):
   6 linhas (base, base-cor, addon1, addon1-cor, addon2, addon2-cor) × N quadros de 64×64.
   Pintura igual à do cliente: na folha "-cor", amarelo = cabeça, vermelho = corpo, verde = pernas, azul = pés;
   o pixel da base é multiplicado pela cor escolhida da paleta de 133 cores do Tibia.
   Animação: um só requestAnimationFrame para todos; para com a aba escondida, fora da tela e com reduced-motion. */
const Avatar = (() => {
  const PAL = [
    0xFFFFFF, 0xFFD4BF, 0xFFE9BF, 0xFFFFBF, 0xE9FFBF, 0xD4FFBF, 0xBFFFBF, 0xBFFFD4, 0xBFFFE9, 0xBFFFFF, 0xBFE9FF, 0xBFD4FF, 0xBFBFFF, 0xD4BFFF, 0xE9BFFF, 0xFFBFFF, 0xFFBFE9, 0xFFBFD4, 0xFFBFBF,
    0xDADADA, 0xBF9F8F, 0xBFAF8F, 0xBFBF8F, 0xAFBF8F, 0x9FBF8F, 0x8FBF8F, 0x8FBF9F, 0x8FBFAF, 0x8FBFBF, 0x8FAFBF, 0x8F9FBF, 0x8F8FBF, 0x9F8FBF, 0xAF8FBF, 0xBF8FBF, 0xBF8FAF, 0xBF8F9F, 0xBF8F8F,
    0xB6B6B6, 0xBF7F5F, 0xBFAF8F, 0xBFBF5F, 0x9FBF5F, 0x7FBF5F, 0x5FBF5F, 0x5FBF7F, 0x5FBF9F, 0x5FBFBF, 0x5F9FBF, 0x5F7FBF, 0x5F5FBF, 0x7F5FBF, 0x9F5FBF, 0xBF5FBF, 0xBF5F9F, 0xBF5F7F, 0xBF5F5F,
    0x919191, 0xBF6A3F, 0xBF943F, 0xBFBF3F, 0x94BF3F, 0x6ABF3F, 0x3FBF3F, 0x3FBF6A, 0x3FBF94, 0x3FBFBF, 0x3F94BF, 0x3F6ABF, 0x3F3FBF, 0x6A3FBF, 0x943FBF, 0xBF3FBF, 0xBF3F94, 0xBF3F6A, 0xBF3F3F,
    0x6D6D6D, 0xFF5500, 0xFFAA00, 0xFFFF00, 0xAAFF00, 0x54FF00, 0x00FF00, 0x00FF54, 0x00FFAA, 0x00FFFF, 0x00A9FF, 0x0055FF, 0x0000FF, 0x5500FF, 0xA900FF, 0xFE00FF, 0xFF00AA, 0xFF0055, 0xFF0000,
    0x484848, 0xBF3F00, 0xBF7F00, 0xBFBF00, 0x7FBF00, 0x3FBF00, 0x00BF00, 0x00BF3F, 0x00BF7F, 0x00BFBF, 0x007FBF, 0x003FBF, 0x0000BF, 0x3F00BF, 0x7F00BF, 0xBF00BF, 0xBF007F, 0xBF003F, 0xBF0000,
    0x242424, 0x7F2A00, 0x7F5500, 0x7F7F00, 0x557F00, 0x2A7F00, 0x007F00, 0x007F2A, 0x007F55, 0x007F7F, 0x00547F, 0x002A7F, 0x00007F, 0x2A007F, 0x54007F, 0x7F007F, 0x7F0055, 0x7F002A, 0x7F0000,
  ];
  const DEFAULT = { head: 78, body: 69, legs: 58, feet: 76, addons: 0 }; // cores de um personagem novo no Tibia
  const hex = i => '#' + (PAL[i] ?? 0).toString(16).padStart(6, '0');
  const SPEED = { 1: 500, 2: 350, 3: 300, 4: 150, 5: 150, 6: 150, 7: 150, 8: 80 }; // ms por quadro, pelo nº de quadros (como o cliente)
  const still = matchMedia('(prefers-reduced-motion: reduce)');
  let index = null, indexP = null;
  const sheets = new Map(), strips = new Map(), live = new Set();

  const list = () => indexP || (indexP = fetch('outfits/index.json').then(r => r.ok ? r.json() : []).catch(() => []).then(x => (index = x)));
  const info = t => index && index.find(o => o.t === t) || null;
  // Mesmo outfit no outro sexo (Mage ↔ Mage), ou null.
  // Nobleman ↔ Noblewoman, Norseman ↔ Norsewoman: os únicos com nome diferente por sexo.
  const base = n => n.replace(/woman\b/, 'man');
  const pair = (t, g) => { const m = info(t); return m && index.find(o => o.g === g && base(o.n) === base(m.n)) || null; };
  const sheet = (t, d) => { const k = d == null ? t : 'd' + t; // d: folha com as 4 direções (outfits/d), para o cenário do Guia
    if (!sheets.has(k)) sheets.set(k, new Promise((ok, no) => { const i = new Image(); i.onload = () => ok(i); i.onerror = no; i.src = d == null ? `outfits/${t}.png` : `outfits/d/${t}.png`; }));
    return sheets.get(k);
  };

  // Quadros compostos e pintados de um visual: canvas com n quadros lado a lado (n = 1 para o quadro parado).
  function strip(o, all, d) { // d: 0 norte, 1 leste, 2 sul, 3 oeste (só no cenário); sem d, a folha de sempre (sul)
    const key = [o.type, o.addons, o.head, o.body, o.legs, o.feet, all ? 'a' : '1', d ?? ''].join(',');
    if (!strips.has(key)) strips.set(key, (async () => {
      await list(); const m = info(o.type); if (!m) return null;
      const img = await sheet(o.type, d), n = all ? m.f : 1, W = m.w * n, H = m.h, off = (d ?? 0) * 6;
      const src = document.createElement('canvas'); src.width = m.w * m.f; src.height = H * 6 * (d == null ? 1 : 4);
      const sx = src.getContext('2d', { willReadFrequently: true });
      sx.drawImage(img, 0, 0);
      // centro da figura: o Tibia desenha o boneco no canto inferior direito do quadro de 64; aqui ele fica centrado.
      // Caixa = união de todos os quadros (base e addons), para o boneco não tremer entre o quadro parado e a animação.
      let x0 = m.w, y0 = H, x1 = -1, y1 = -1;
      [0, 2, 4].forEach(r => { if (m.rows[r] !== '1') return; const d = sx.getImageData(0, (off + r) * H, m.w * m.f, H).data;
        for (let i = 3, p = 0; i < d.length; i += 4, p++) if (d[i]) { const x = p % (m.w * m.f) % m.w, y = Math.floor(p / (m.w * m.f));
          if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; } });
      const dx = x1 < 0 ? 0 : Math.round((m.w - 1 - x1 - x0) / 2), dy = y1 < 0 ? 0 : Math.round((H - 1 - y1 - y0) / 2);
      const row = r => sx.getImageData(0, (off + r) * H, W, H);
      const out = row(0), tpl = m.rows[1] === '1' ? row(1) : null;
      const over = (d, s) => { for (let i = 0; i < s.data.length; i += 4) { const a = s.data[i + 3]; if (!a) continue; const k = 255 - a;
        d.data[i] = (s.data[i] * a + d.data[i] * k + 127) / 255 | 0; d.data[i + 1] = (s.data[i + 1] * a + d.data[i + 1] * k + 127) / 255 | 0;
        d.data[i + 2] = (s.data[i + 2] * a + d.data[i + 2] * k + 127) / 255 | 0; d.data[i + 3] = 255; } };
      [[1, 2], [2, 4]].forEach(([bit, r]) => { if (o.addons & bit && m.rows[r] === '1') { over(out, row(r)); if (tpl && m.rows[r + 1] === '1') over(tpl, row(r + 1)); } });
      if (tpl) {
        const c = [o.head, o.body, o.legs, o.feet].map(i => PAL[i] ?? 0), t = tpl.data, d = out.data;
        for (let i = 0; i < t.length; i += 4) {
          const r = t[i], g = t[i + 1], b = t[i + 2];
          const v = r && g && !b ? c[0] : r && !g && !b ? c[1] : !r && g && !b ? c[2] : !r && !g && b ? c[3] : -1;
          if (v < 0) continue;
          d[i] = d[i] * (v >> 16 & 255) / 255; d[i + 1] = d[i + 1] * (v >> 8 & 255) / 255; d[i + 2] = d[i + 2] * (v & 255) / 255;
        }
      }
      const cv = document.createElement('canvas'); cv.width = W; cv.height = H; cv.getContext('2d').putImageData(out, 0, 0);
      return { cv, f: n, w: m.w, h: m.h, dx, dy, ms: SPEED[m.f] ?? 80 };
    })());
    return strips.get(key);
  }

  // Relógio único: só desenha os avatares ligados (on), visíveis na tela e com a aba à vista.
  let raf = 0;
  const run = () => { if (!raf && !still.matches && !document.hidden && [...live].some(a => a.on && a.vis && a.s && a.s.f > 1)) raf = requestAnimationFrame(tick); };
  function tick(now) {
    raf = 0;
    live.forEach(a => { if (!a.c.isConnected) { live.delete(a); io.unobserve(a.c); return; } if (a.on && a.vis) draw(a, now); });
    run();
  }
  function draw(a, now) {
    const s = a.s; if (!s) return;
    const k = a.on && !still.matches && s.f > 1 ? Math.floor(now / s.ms) % s.f : 0;
    if (k === a.k && s === a.drawn) return; a.k = k; a.drawn = s;
    const x = a.c.getContext('2d'), n = a.c.width;
    x.clearRect(0, 0, n, n); x.imageSmoothingEnabled = false;
    x.drawImage(s.cv, k * s.w, 0, s.w, s.h, s.dx * a.z, s.dy * a.z, s.w * a.z, s.h * a.z);
  }
  const io = new IntersectionObserver(es => { es.forEach(e => { const a = e.target._av; if (a) a.vis = e.isIntersecting; }); run(); });
  document.addEventListener('visibilitychange', run);
  still.addEventListener?.('change', () => { live.forEach(a => { a.k = -1; draw(a, 0); }); run(); });

  // Canvas com o avatar. size: 64 ou 128 (só escala inteira, senão o pixel art borra).
  // hero: anima sempre. Com host: parado no 1º quadro; anima enquanto o host tem hover ou foco dentro.
  function el(o, size, { label, host } = {}) {
    const c = document.createElement('canvas'), z = Math.max(1, Math.round(size / 64)) * Math.max(1, Math.round(devicePixelRatio));
    c.className = 'av'; c.width = c.height = 64 * z; c.style.width = c.style.height = size + 'px';
    if (label) { c.setAttribute('role', 'img'); c.setAttribute('aria-label', label); } else c.setAttribute('aria-hidden', 'true');
    const a = { c, z, k: -1, s: null, drawn: null, on: !host, vis: true }; c._av = a;
    const load = all => strip(o, all).then(s => { if (s && (all || !a.s)) { a.s = s; a.k = -1; draw(a, performance.now()); run(); } }).catch(() => {});
    load(!host);
    if (host) {
      const on = () => { a.on = true; if (!a.s || a.s.f === 1) load(true); run(); };
      const off = () => { if (host.matches(':hover') || host.matches(':focus-within')) return; a.on = false; a.k = -1; draw(a, 0); };
      host.addEventListener('mouseenter', on); host.addEventListener('focusin', on);
      host.addEventListener('mouseleave', off); host.addEventListener('focusout', () => setTimeout(off));
    }
    live.add(a); io.observe(c);
    return c;
  }
  const label = o => { const m = info(o.type); if (!m) return 'Avatar';
    const ad = [o.addons & 1 && '1', o.addons & 2 && '2'].filter(Boolean);
    return `${m.n} ${m.g ? 'masculino' : 'feminino'}, ${ad.length ? 'addons ' + ad.join(' e ') : 'sem addons'}`; };

  // Boneco que anda pelo cenário: vira para a direção pedida e só anima enquanto anda.
  function walker(o, size) {
    const c = el(o, size, { host: document.createElement('div') }), a = c._av; let d = 2; // host solto: o el() não sobrescreve a folha da direção
    const load = () => strip(o, true, d).then(s => { if (s) { a.s = s; a.k = -1; draw(a, a.on ? performance.now() : 0); run(); } }).catch(() => {});
    load();
    return { c, dir(x) { if (x !== d) { d = x; load(); } }, move(on) { if (on !== a.on) { a.on = on; a.k = -1; draw(a, on ? performance.now() : 0); run(); } } };
  }

  return { el, walker, list, info, pair, label, hex, PAL, DEFAULT, get index() { return index; } };
})();
