"""Gera o ícone do Huntbook ("Nó"): python tools/gerar-icone.py
As 3 cores ficam em docs/marca/<cor>/; a PADRAO também vai para wwwroot/ (o ícone do site)."""
from math import cos, sin, radians
from pathlib import Path
from PIL import Image, ImageDraw

RAIZ = Path(__file__).resolve().parent.parent
PADRAO = 'preto'
# fundo, símbolo, borda do logo (só o preto precisa, para não sumir no header preto)
CORES = {'preto': ('#111111', '#ffffff', '#2a2a2a'), 'vermelho': ('#cf2329', '#ffffff', None), 'branco': ('#ffffff', '#111111', None)}

def arm(w, end):
    """Um braço: centro -> topo -> direita -> desce até y=end, traço w com quinas vivas (grade 64)."""
    pts, h, out = [(32, 32), (32, 6), (54.5, 19), (54.5, end)], w / 2, []
    def normal(a, b):
        dx, dy = b[0] - a[0], b[1] - a[1]
        n = (dx * dx + dy * dy) ** .5
        return -dy / n, dx / n
    ns = [normal(a, b) for a, b in zip(pts, pts[1:])]
    for s in (1, -1):
        side = []
        for i, (x, y) in enumerate(pts):
            a, b = ns[max(i - 1, 0)], ns[min(i, len(ns) - 1)]
            k = s * h / (1 + a[0] * b[0] + a[1] * b[1])
            side.append((x + (a[0] + b[0]) * k, y + (a[1] + b[1]) * k))
        out += side[::s]
    return out

def icon(size, bg, fg, w=7, end=35, scale=.72, radius=0, ring=None):
    N = size * 16
    im = Image.new('RGBA', (N, N), bg + '00')
    d = ImageDraw.Draw(im)
    d.rounded_rectangle((0, 0, N - 1, N - 1), radius * N, fill=bg, outline=ring, width=N // 32 if ring else 0)
    for t in (0, 120, 240):
        c, s = cos(radians(t)), sin(radians(t))
        d.polygon([(N / 2 + ((x - 32) * c - (y - 32) * s) * scale * N / 64,
                    N / 2 + ((x - 32) * s + (y - 32) * c) * scale * N / 64) for x, y in arm(w, end)], fill=fg)
    return im.resize((size, size), Image.BOX)

if __name__ == '__main__':
    for cor, (bg, fg, ring) in CORES.items():
        for out in [RAIZ / 'docs' / 'marca' / cor] + [RAIZ / 'wwwroot'] * (cor == PADRAO):
            out.mkdir(parents=True, exist_ok=True)
            icon(256, bg, fg, scale=.8, radius=6 / 32, ring=ring).save(out / 'logo.png')  # mesmo canto do .logo no CSS
            icon(180, bg, fg).save(out / 'apple-touch-icon.png')  # o iOS arredonda
            icon(32, bg, fg, scale=.8, radius=.2).save(out / 'favicon-32.png')
            icon(16, bg, fg, w=9, end=27, scale=8 / 9, radius=.2).save(out / 'favicon-16.png')  # traços verticais de 2 px exatos, para não borrar
