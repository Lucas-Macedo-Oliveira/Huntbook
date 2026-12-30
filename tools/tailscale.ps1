# Coloca o Huntbook do seu PC na internet pelo Tailscale Funnel: endereço FIXO com HTTPS (https://<pc>.<rede>.ts.net),
# grátis e sem tela de aviso para o visitante. O site só fica no ar com o PC ligado.
#   Ligar:     & "D:\Bounty Task Rubinot\tools\tailscale.ps1"
#   Desligar:  & "D:\Bounty Task Rubinot\tools\tailscale.ps1" -Desligar
# Antes (uma vez): instalar o Tailscale e entrar na conta. Passo a passo: docs/TUNEL.md
param([switch] $Desligar)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent

$ts = (Get-Command tailscale -ErrorAction SilentlyContinue).Source
if (-not $ts) { $ts = Join-Path $env:ProgramFiles 'Tailscale\tailscale.exe' }
if (-not (Test-Path $ts)) { throw 'Não achei o Tailscale. Instale pelo site oficial tailscale.com/download (Windows) e rode de novo.' }

if ($Desligar) { & $ts funnel reset; Write-Host 'Funnel desligado: o site saiu da internet (no PC ele continua em localhost:5080).'; exit 0 }

# 1. conectado na conta?
$st = & $ts status --json | ConvertFrom-Json
if ($st.BackendState -ne 'Running') {
    Write-Host 'Entrando na conta do Tailscale: vai abrir o navegador; faça login e volte aqui.'
    & $ts up
    $st = & $ts status --json | ConvertFrom-Json
    if ($st.BackendState -ne 'Running') { throw 'O Tailscale não conectou. Abra o app do Tailscale (perto do relógio) e faça login.' }
}
$dns = $st.Self.DNSName.TrimEnd('.')
if (-not $dns) { throw 'O Tailscale não informou o nome do PC. Ative o MagicDNS em login.tailscale.com/admin/dns e rode de novo.' }
$link = "https://$dns"

# 2. o site precisa estar rodando em localhost:5080
function Test-Site { try { (Invoke-WebRequest 'http://localhost:5080/' -UseBasicParsing -TimeoutSec 3).StatusCode -eq 200 } catch { $false } }
if (-not (Test-Site)) {
    Write-Host 'O Huntbook não está rodando. Ligando numa janela separada (feche-a para desligar o site)...'
    Start-Process powershell -ArgumentList '-NoExit', '-Command', "dotnet run --project `"$root\BountyTaskRubinot.csproj`" --no-launch-profile"
    for ($i = 0; $i -lt 60 -and -not (Test-Site); $i++) { Start-Sleep 1 }
    if (-not (Test-Site)) { throw 'O site não respondeu em 60 s. Veja a outra janela para o erro.' }
}

# 3. liga o Funnel (fica ligado em segundo plano até "-Desligar" ou reiniciar o Tailscale).
#    Na primeira vez o Tailscale mostra um link para PERMITIR o Funnel na sua conta: abra, aceite e rode este script de novo.
Write-Host 'Ligando o Funnel...'
& $ts funnel --bg 5080
if ($LASTEXITCODE -ne 0) { throw 'O Tailscale não ligou o Funnel. Se apareceu um link acima, abra-o, permita o Funnel e rode de novo.' }

# 4. autoteste: o site abre pelo link, e o validador (só do dono) NÃO abre. Se abrir, desliga tudo na hora.
Write-Host 'Testando o link (pode levar até 1 min na primeira vez, por causa do certificado HTTPS)...'
$ok = $false
for ($i = 0; $i -lt 12 -and -not $ok; $i++) { Start-Sleep 5; try { $ok = (Invoke-WebRequest $link -UseBasicParsing -TimeoutSec 15).StatusCode -eq 200 } catch {} }
$vaza = $false; try { $vaza = (Invoke-WebRequest "$link/validar.html" -UseBasicParsing -TimeoutSec 15).StatusCode -eq 200 } catch {}
if ($vaza) { & $ts funnel reset; throw 'PERIGO: o validador abriu pelo link público. Desliguei o Funnel. Avise o Claude antes de ligar de novo.' }

Write-Host ''
Write-Host '=================================================================' -ForegroundColor Green
Write-Host "  LINK DO SITE:  $link" -ForegroundColor Green
if ($ok) { Write-Host '  (testado e fixo: é sempre o mesmo. Copiado para a área de transferência)' -ForegroundColor Green }
else { Write-Host '  ATENÇÃO: o link ainda não abriu. Espere 1 min e abra no celular (Wi-Fi desligado).' -ForegroundColor Yellow }
Write-Host '=================================================================' -ForegroundColor Green
Write-Host 'O Funnel fica ligado mesmo fechando esta janela. Para tirar o site da internet:'
Write-Host '  & "D:\Bounty Task Rubinot\tools\tailscale.ps1" -Desligar'
Set-Clipboard $link
