# Coloca o Huntbook do seu PC na internet por um túnel do Cloudflare (grátis, sem abrir portas no roteador).
# O site só fica no ar enquanto esta janela e o PC estiverem ligados. Para desligar: Ctrl+C nesta janela.
#
# Endereço: Quick Tunnel do Cloudflare = https://<palavras-aleatórias>.trycloudflare.com, que MUDA toda vez que você roda.
# Para um endereço fixo é preciso um domínio próprio no Cloudflare (docs/TUNEL.md).
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$dir = Join-Path $PSScriptRoot 'cloudflared'          # no HD (D:), não no SSD
$exe = Join-Path $dir 'cloudflared.exe'
$url = 'https://github.com/cloudflare/cloudflared/releases/latest/download/cloudflared-windows-amd64.exe'

if (-not (Test-Path $exe)) {
    Write-Host "Falta o cloudflared (programa oficial do Cloudflare, cerca de 60 MB)."
    Write-Host "Ele será baixado de: $url"
    Write-Host "e guardado em:       $exe"
    if ((Read-Host 'Baixar agora? (s/n)') -notmatch '^[sS]') { Write-Host 'Cancelado.'; exit 1 }
    New-Item -ItemType Directory -Force $dir | Out-Null
    Invoke-WebRequest -Uri $url -OutFile $exe -UseBasicParsing
    $sig = Get-AuthenticodeSignature $exe
    if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Subject -notmatch 'Cloudflare') {
        Remove-Item $exe -Force
        throw "A assinatura digital do arquivo não é do Cloudflare ($($sig.Status)). Arquivo apagado; nada foi executado."
    }
    Write-Host "Baixado e conferido: assinado por Cloudflare."
}

# o site precisa estar rodando em localhost:5080
function Test-Site { try { (Invoke-WebRequest 'http://localhost:5080/' -UseBasicParsing -TimeoutSec 3).StatusCode -eq 200 } catch { $false } }
if (-not (Test-Site)) {
    Write-Host 'O Huntbook não está rodando. Ligando numa janela separada (feche-a para desligar o site)...'
    Start-Process powershell -ArgumentList '-NoExit', '-Command', "dotnet run --project `"$root\BountyTaskRubinot.csproj`" --no-launch-profile"
    for ($i = 0; $i -lt 60 -and -not (Test-Site); $i++) { Start-Sleep 1 }
    if (-not (Test-Site)) { throw 'O site não respondeu em 60 s. Veja a outra janela para o erro.' }
}

# um túnel antigo deste script ainda aberto: fecha (só o nosso cloudflared.exe; outro qualquer fica)
Get-Process cloudflared -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe } | ForEach-Object { Write-Host "Fechando o túnel antigo (processo $($_.Id))..."; Stop-Process -Id $_.Id -Force }
# porta livre para o cloudflared informar o link (a fixa podia estar ocupada)
$l = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback, 0); $l.Start(); $mport = $l.LocalEndpoint.Port; $l.Stop()

Write-Host ''
Write-Host 'Ligando o túnel... (as linhas INF são o log do Cloudflare; o link aparece destacado logo abaixo)'
$p = Start-Process $exe -ArgumentList 'tunnel', '--no-autoupdate', '--metrics', "127.0.0.1:$mport", '--url', 'http://localhost:5080' -NoNewWindow -PassThru
try {
    $hostName = $null
    for ($i = 0; $i -lt 60 -and -not $hostName -and -not $p.HasExited; $i++) { Start-Sleep 1; try { $hostName = (Invoke-RestMethod "http://127.0.0.1:$mport/quicktunnel" -TimeoutSec 2).hostname } catch {} }
    if (-not $hostName) { throw 'O túnel não informou o endereço em 60 s. Feche e rode de novo.' }
    $link = "https://$hostName"
    $ok = $false
    for ($i = 0; $i -lt 36 -and -not $ok; $i++) { Start-Sleep 5; try { $ok = (Invoke-WebRequest $link -UseBasicParsing -TimeoutSec 10).StatusCode -eq 200 } catch {} }
    Write-Host ''
    Write-Host '=================================================================' -ForegroundColor Green
    Write-Host "  LINK DO SITE:  $link" -ForegroundColor Green
    if ($ok) { Write-Host '  (testado: abre de fora. Copiado para a área de transferência)' -ForegroundColor Green }
    else { Write-Host '  ATENÇÃO: o link ainda não abre de fora depois de 3 min. Feche (Ctrl+C) e rode de novo: sai um link novo.' -ForegroundColor Yellow }
    Write-Host '=================================================================' -ForegroundColor Green
    Write-Host 'Deixe esta janela aberta. Ctrl+C desliga o túnel.'
    Set-Clipboard $link
    Wait-Process -Id $p.Id
} finally { if (-not $p.HasExited) { Stop-Process -Id $p.Id -Force } }
