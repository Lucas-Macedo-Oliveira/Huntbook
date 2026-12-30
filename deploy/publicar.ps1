# Gera a pasta para o servidor Linux em D:\Bounty Task Rubinot\publish (self-contained: o servidor não precisa instalar .NET).
# Não leva a pasta data\ (senha do banco local, chaves de login, dados minerados) nem versoes\.
# Servidor ARM (ex.: Oracle Cloud Always Free, Ampere A1): .\publicar.ps1 -Rid linux-arm64
param([ValidateSet('linux-x64', 'linux-arm64')] [string] $Rid = 'linux-x64')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$out = Join-Path $root 'publish'
if (Test-Path $out) { Get-ChildItem $out -Force | Remove-Item -Recurse -Force } # esvazia: a pasta pode estar aberta no Explorer
dotnet publish (Join-Path $root 'BountyTaskRubinot.csproj') -c Release -r $Rid --self-contained true -p:PublishSingleFile=false -o $out
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish falhou' }
Copy-Item (Join-Path $root 'deploy') (Join-Path $out 'deploy') -Recurse
# ferramentas só do dono (validar respostas da mineração): não vão para a internet
Get-ChildItem (Join-Path $out 'wwwroot') -Filter 'validar*' | Remove-Item -Force
if (Test-Path (Join-Path $out 'data')) { Remove-Item (Join-Path $out 'data') -Recurse -Force }
foreach ($f in 'BountyTaskRubinot', 'wwwroot\index.html', 'wwwroot\logo.png', 'deploy\servidor-setup.sh') { if (-not (Test-Path (Join-Path $out $f))) { throw "faltou $f no publish" } }
if (Get-ChildItem (Join-Path $out 'wwwroot') -Filter 'validar*') { throw 'validador não pode ir para o servidor' }
if (Get-ChildItem $out -Recurse -Filter 'mysql.conn') { throw 'mysql.conn não pode ir para o servidor' }
"Pronto: $out  ($([math]::Round((Get-ChildItem $out -Recurse | Measure-Object Length -Sum).Sum / 1MB)) MB)"
