# Coloca o Huntbook do seu PC na internet pelo ngrok, com ENDEREÇO FIXO grátis (https://<nome>.ngrok-free.app).
# O site só fica no ar enquanto esta janela e o PC estiverem ligados. Ctrl+C desliga.
# No plano grátis, o visitante vê uma tela de aviso do ngrok ("Visit Site") antes do site.
# Passo a passo da conta: docs/TUNEL.md
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$dir = Join-Path $PSScriptRoot 'ngrok'                     # no HD (D:), não no SSD
$exe = Join-Path $dir 'ngrok.exe'
$cfg = Join-Path $dir 'ngrok.yml'                          # guarda o seu token: não mande este arquivo para ninguém
$domFile = Join-Path $dir 'dominio.txt'
$zipUrl = 'https://bin.equinox.io/c/bNyj1mQVY4c/ngrok-v3-stable-windows-amd64.zip'

if (-not (Test-Path $exe)) {
    Write-Host "Falta o ngrok (programa oficial do ngrok, cerca de 10 MB compactado)."
    Write-Host "Ele será baixado de: $zipUrl"
    Write-Host "e guardado em:       $dir"
    if ((Read-Host 'Baixar agora? (s/n)') -notmatch '^[sS]') { Write-Host 'Cancelado.'; exit 1 }
    New-Item -ItemType Directory -Force $dir | Out-Null
    $zip = Join-Path $dir 'ngrok.zip'
    Invoke-WebRequest -Uri $zipUrl -OutFile $zip -UseBasicParsing
    try { Expand-Archive $zip -DestinationPath $dir -Force -ErrorAction Stop } catch { }
    Remove-Item $zip -Force -ErrorAction SilentlyContinue
    if (-not (Test-Path $exe)) { throw 'O Windows bloqueou o ngrok (o antivírus marca o ngrok como "software possivelmente indesejado"). Nada foi executado. Veja docs/TUNEL.md.' }
    $sig = Get-AuthenticodeSignature $exe
    if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Subject -notmatch 'ngrok') {
        Remove-Item $exe -Force
        throw "A assinatura digital do arquivo não é do ngrok ($($sig.Status)). Arquivo apagado; nada foi executado."
    }
    Write-Host "Baixado e conferido: assinado por ngrok."
}

# token da conta (uma vez só). Fica em tools\ngrok\ngrok.yml, no HD; o publicar.ps1 não leva a pasta tools.
if (-not (Test-Path $cfg)) {
    Write-Host ''
    Write-Host 'Cole o seu Authtoken do ngrok (dashboard.ngrok.com > Your Authtoken). Ele não aparece na tela.'
    $sec = Read-Host 'Authtoken' -AsSecureString
    $tok = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($sec))
    if ($tok.Trim().Length -lt 20) { throw 'Token vazio ou curto demais. Rode de novo.' }
    & $exe config add-authtoken $tok.Trim() --config $cfg | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'O ngrok recusou o token.' }
    $tok = $null
    Write-Host 'Token guardado.'
}

# endereço fixo grátis (uma vez só)
if (-not (Test-Path $domFile)) {
    Write-Host ''
    Write-Host 'Cole o seu endereço fixo grátis (dashboard.ngrok.com > Domains), por exemplo: nome-qualquer.ngrok-free.app'
    $d = (Read-Host 'Endereço').Trim() -replace '^https?://', '' -replace '/.*$', ''
    if ($d -notmatch '^[a-z0-9-]+(\.[a-z0-9-]+)+$') { throw "Endereço inválido: $d" }
    Set-Content -Path $domFile -Value $d -Encoding ascii
}
$dom = (Get-Content $domFile -Raw).Trim()

# o site precisa estar rodando em localhost:5080
function Test-Site { try { (Invoke-WebRequest 'http://localhost:5080/' -UseBasicParsing -TimeoutSec 3).StatusCode -eq 200 } catch { $false } }
if (-not (Test-Site)) {
    Write-Host 'O Huntbook não está rodando. Ligando numa janela separada (feche-a para desligar o site)...'
    Start-Process powershell -ArgumentList '-NoExit', '-Command', "dotnet run --project `"$root\BountyTaskRubinot.csproj`" --no-launch-profile"
    for ($i = 0; $i -lt 60 -and -not (Test-Site); $i++) { Start-Sleep 1 }
    if (-not (Test-Site)) { throw 'O site não respondeu em 60 s. Veja a outra janela para o erro.' }
}

Write-Host ''
Write-Host '=================================================================' -ForegroundColor Green
Write-Host "  LINK DO SITE:  https://$dom" -ForegroundColor Green
Write-Host '  (fixo: é sempre o mesmo. Copiado para a área de transferência)' -ForegroundColor Green
Write-Host '=================================================================' -ForegroundColor Green
Write-Host 'Deixe esta janela aberta. Ctrl+C desliga.'
Set-Clipboard "https://$dom"
& $exe http 5080 --url "https://$dom" --config $cfg
