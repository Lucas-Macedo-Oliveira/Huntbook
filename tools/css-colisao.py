# Teste de regressão de CSS: acha classe que é regra solta (".ad {") E também usada como classe "local" de outro bloco (".ap-side .ad {").
# Foi assim que a animação do login (.ad 560×440) esticou a linha dos addons no perfil (30/12/2026).
# Rode depois de mexer no CSS:  python -I tools\css-colisao.py   (sai com erro se aparecer colisão nova)
import re, sys
from pathlib import Path

css = (Path(__file__).resolve().parent.parent / 'wwwroot' / 'css' / 'app.css').read_text(encoding='utf-8')
css = re.sub(r'/\*.*?\*/', '', css, flags=re.S)
sels = [s.strip() for blk in re.findall(r'([^{}]+)\{', css) for s in blk.split(',')]
solta = {m.group(1) for s in sels if (m := re.fullmatch(r'\.([\w-]+)(?::[\w-]+(?:\([^)]*\))?)*', s))}
local = {}
for s in sels:
    parts = s.split()
    if len(parts) > 1 and (m := re.fullmatch(r'\.([\w-]+)', parts[-1])):
        local.setdefault(m.group(1), set()).add(s)
# As que já existiam em 30/12/2026 (quase todas são ajustes do mesmo componente) ficam na base; o teste falha só com nome NOVO.
# Colisão nova: confira se a regra solta dá caixa (width/height/position) a outro componente; se der, renomeie a local.
base_f = Path(__file__).with_name('css-colisao-base.txt')
col = sorted(k for k in local if k in solta)
if '--base' in sys.argv: base_f.write_text('\n'.join(col) + '\n', encoding='utf-8'); print(len(col), 'gravadas na base'); sys.exit()
novas = [k for k in col if k not in set(base_f.read_text(encoding='utf-8').split())]
for k in novas: print(f'NOVA .{k}: solta e também em {sorted(local[k])[:3]}')
assert not novas, f'{len(novas)} colisão(ões) nova(s) de classe no CSS'
assert 'vt' not in col, '.vt (animação do login, antes .ad) voltou a ser usada como classe local (perfil > Aparência)'
print('css ok:', len(col), 'colisões antigas conhecidas, nenhuma nova')
