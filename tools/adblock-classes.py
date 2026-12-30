# Teste de regressão: nenhuma classe ou id do site pode ter nome de "anúncio".
# Bloqueadores (o do Opera GX vem ligado; uBlock, AdBlock) escondem elementos com classes como .ad, .ad-card, .banner-ad, .sponsor.
# Em 30/12/2026 a animação do login usava o prefixo "ad-" e aparecia cortada e preta no Opera GX (renomeada para "vt-").
# Rode depois de mexer no site:  python -I tools\adblock-classes.py   (sai com erro se achar nome proibido)
import re
from pathlib import Path

www = Path(__file__).resolve().parent.parent / 'wwwroot'
# palavra proibida como pedaço inteiro do nome (separado por - ou _): ad, ads, advert..., sponsor..., banner, promo, adbox
BAD = re.compile(r'(?:^|[-_])(?:ads?|advert\w*|sponsor\w*|banner\w*|promo\w*|adbox|adsbox)(?:[-_]|$)', re.I)

def nomes(texto, css):
    texto = re.sub(r'/\*.*?\*/', '', texto, flags=re.S)
    if css:  # seletores .classe e #id
        return set(re.findall(r'(?<![\w-])[.#]([a-zA-Z_][\w-]*)', re.sub(r'\{[^{}]*\}', '{}', texto)))
    achou = set()
    for v in re.findall(r'''class(?:Name)?\s*=\s*["']([^"']*)["']''', texto): achou.update(v.split())
    for v in re.findall(r'''\bid\s*=\s*["']([^"']*)["']''', texto): achou.update(v.split())
    # el('div', 'a b'), classList.add/toggle('x'), querySelector('.x')
    for v in re.findall(r'''\bel\(\s*'[\w-]+'\s*,\s*'([^']*)'|classList\.(?:add|remove|toggle|contains)\(\s*'([^']*)'|className\s*\+?=\s*'([^']*)\'''', texto):
        for g in v: achou.update(g.split())
    for v in re.findall(r'''querySelector(?:All)?\(\s*'([^']*)'|closest\(\s*'([^']*)\'''', texto):
        for g in v: achou.update(re.findall(r'[.#]([a-zA-Z_][\w-]*)', g))
    return achou

ruins = {}
for f in [*www.glob('*.html'), *www.glob('css/*.css'), *www.glob('js/*.js')]:
    for n in nomes(f.read_text(encoding='utf-8'), f.suffix == '.css'):
        if BAD.search(n): ruins.setdefault(n, set()).add(f.name)

# autoteste do detector: pega os nomes que quebraram, deixa passar os parecidos inocentes
for n in ['ad', 'ad-card', 'vt-ad', 'ads', 'banner-top', 'sponsored', 'x_ad_y']: assert BAD.search(n), n
for n in ['add', 'addons', 'head', 'load', 'vt-card', 'badge', 'shadow', 'ad2']: assert not BAD.search(n), n

for n, fs in sorted(ruins.items()): print(f'PROIBIDO .{n} em {sorted(fs)}: bloqueador de anúncio esconde; renomeie')
assert not ruins, f'{len(ruins)} nome(s) com cara de anúncio'
print('adblock ok: nenhuma classe/id com nome de anúncio')
