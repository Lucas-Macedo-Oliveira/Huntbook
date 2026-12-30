# Cria o banco bounty_task e o usuário btr_app (só com acesso a esse banco). Rode depois de mover o MySQL para o D:.
# Pede a senha do root do MySQL no terminal. A senha do btr_app é gerada aqui e gravada em data\mysql.conn (no D:).
$ErrorActionPreference = 'Stop'
$mysql = 'C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe'
$conn = Join-Path $PSScriptRoot '..\data\mysql.conn'

$abc = [char[]]'abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789'
$bytes = New-Object byte[] 28; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$pw = -join ($bytes | ForEach-Object { $abc[$_ % $abc.Length] })

$sql = @"
CREATE DATABASE IF NOT EXISTS bounty_task CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
CREATE USER IF NOT EXISTS 'btr_app'@'localhost' IDENTIFIED BY '$pw';
ALTER USER 'btr_app'@'localhost' IDENTIFIED BY '$pw';
GRANT SELECT, INSERT, UPDATE, DELETE, CREATE, ALTER, INDEX, DROP ON bounty_task.* TO 'btr_app'@'localhost';
"@
Write-Host 'Digite a senha do root do MySQL:'
$sql | & $mysql -u root -p
if ($LASTEXITCODE) { throw 'O MySQL recusou. Confira a senha do root e se o serviço MySQL80 está rodando.' }
[IO.File]::WriteAllText($conn, "Server=localhost;Port=3306;Database=bounty_task;User ID=btr_app;Password=$pw")
Write-Host "Pronto: banco bounty_task criado. A conexão do site ficou em $conn"
