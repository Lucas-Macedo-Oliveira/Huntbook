import sys
from PIL import Image
src = Image.open(sys.argv[1]).convert('L')
W, H = src.size
# fundo preto -> transparente; cinzas clareados; branco mantido
alpha = src.point(lambda v: 0 if v < 14 else 255)
lit = src.point(lambda v: v if v >= 200 else min(235, int(v * 1.75)))
rgba = Image.merge('RGBA', (lit, lit, lit, alpha))
bbox = alpha.getbbox()
x0, y0, x1, y1 = bbox; side = int(max(x1 - x0, y1 - y0) * 1.04); cx, cy = (x0 + x1) // 2, (y0 + y1) // 2
crop = rgba.crop((cx - side // 2, cy - side // 2, cx + side // 2, cy + side // 2))
def down(im, t):
    while im.width // 2 > t: im = im.resize((im.width // 2, im.height // 2), Image.LANCZOS)
    return im.resize((t, t), Image.LANCZOS)
for t in (16, 32): down(crop, t).save(f'prop-{t}.png')
print(bbox, side)
