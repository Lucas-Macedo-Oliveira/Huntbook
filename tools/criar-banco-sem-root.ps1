#Requires -RunAsAdministrator
# Cria o banco bounty_task e o usuário btr_app SEM a senha do root (e, se quiser, define uma senha nova para o root).
# Como: põe um init-file no my.ini, reinicia o serviço (o MySQL roda o SQL ao ligar), tira o init-file e reinicia de novo.
$ErrorActionPreference = 'Stop'
$ini = 'C:\ProgramData\MySQL\MySQL Server 8.0\my.ini'
$mysql = 'C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe'
$init = 'D:\MySQL\init-btr.sql'
$conn = Join-Path $PSScriptRoot '..\data\mysql.conn'
$latin1 = [Text.Encoding]::GetEncoding(28591)

$abc = [char[]]'abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789'
$bytes = New-Object byte[] 28; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$pw = -join ($bytes | ForEach-Object { $abc[$_ % $abc.Length] })

$sec = Read-Host -AsSecureString 'Nova senha para o root do MySQL (deixe vazio para não mudar)'
$root = [Runtime.InteropServices.Marshal]::PtrToStringBSTR([Runtime.InteropServices.Marshal]::SecureStringToBSTR($sec))
$sql = @"
CREATE DATABASE IF NOT EXISTS bounty_task CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
CREATE USER IF NOT EXISTS 'btr_app'@'localhost' IDENTIFIED BY '$pw';
ALTER USER 'btr_app'@'localhost' IDENTIFIED BY '$pw';
GRANT SELECT, INSERT, UPDATE, DELETE, CREATE, ALTER, INDEX, DROP ON bounty_task.* TO 'btr_app'@'localhost';
"@
if ($root) { $sql += "`nALTER USER 'root'@'localhost' IDENTIFIED BY '$($root.Replace("\", "\\").Replace("'", "''"))';" }
[IO.File]::WriteAllText($init, $sql)

$orig = [IO.File]::ReadAllText($ini, $latin1)
Copy-Item $ini "$ini.antes-init.bak" -Force
try {
  [IO.File]::WriteAllText($ini, ($orig -replace '(?m)^\[mysqld\]\s*$', "[mysqld]`r`ninit-file=D:/MySQL/init-btr.sql"), $latin1)
  Write-Host 'Reiniciando o MySQL para criar o banco...'
  Restart-Service MySQL80
  $ok = $false
  $ErrorActionPreference = 'Continue' # o aviso de senha na linha de comando vai para stderr; não é erro
  foreach ($i in 1..30) { & $mysql -u btr_app "-p$pw" -e 'SELECT 1' bounty_task 2>$null | Out-Null; if ($LASTEXITCODE -eq 0) { $ok = $true; break }; Start-Sleep 1 }
} finally {
  $ErrorActionPreference = 'Stop'
  # Sempre: tira o init-file do my.ini, apaga o arquivo com as senhas e religa normal.
  [IO.File]::WriteAllText($ini, $orig, $latin1)
  Remove-Item $init -Force -ErrorAction SilentlyContinue
  Restart-Service MySQL80
}
if (-not $ok) { throw "O banco não foi criado. Veja o log em D:\MySQL\Data\*.err" }
[IO.File]::WriteAllText($conn, "Server=localhost;Port=3306;Database=bounty_task;User ID=btr_app;Password=$pw")
Write-Host "Pronto: banco bounty_task criado. A conexão do site ficou em $conn"
if ($root) { Write-Host 'A senha do root foi trocada.' }
