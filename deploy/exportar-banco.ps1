# Copia o banco local (suas contas, hunts e personagens) para um arquivo .sql, para levar ao servidor.
# A senha sai de data\mysql.conn e não aparece na tela. Saída: D:\Bounty Task Rubinot\deploy\backup-AAAA-MM-DD.sql
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$c = @{}; (Get-Content (Join-Path $root 'data\mysql.conn') -Raw).Split(';') | ForEach-Object { $p = $_.Split('=', 2); if ($p.Count -eq 2) { $c[$p[0].Trim().ToLower()] = $p[1].Trim() } }
$dump = (Get-Command mysqldump -ErrorAction SilentlyContinue).Source
if (-not $dump) { $dump = 'C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqldump.exe' }
$out = Join-Path $PSScriptRoot ("backup-{0:yyyy-MM-dd}.sql" -f (Get-Date))
$env:MYSQL_PWD = $c['password']
try { & $dump -u $c['user id'] -h $c['server'] --single-transaction --no-tablespaces --no-create-db --result-file=$out $c['database']; if ($LASTEXITCODE -ne 0) { throw 'mysqldump falhou' } }
finally { Remove-Item Env:MYSQL_PWD -ErrorAction SilentlyContinue }
if (-not (Select-String -Path $out -Pattern 'CREATE TABLE `users`' -Quiet)) { throw 'o backup não tem a tabela users' }
"Pronto: $out ($([math]::Round((Get-Item $out).Length / 1KB)) KB). Guarde com cuidado: tem os dados das contas."
