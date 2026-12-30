#Requires -RunAsAdministrator
# Move os dados do MySQL 8.0 do C: (SSD) para D:\MySQL\Data. Rode uma vez, num PowerShell como administrador.
# Se o MySQL não subir com a pasta nova, o my.ini antigo volta e o serviço é religado no C:.
$ErrorActionPreference = 'Stop'
$ini = 'C:\ProgramData\MySQL\MySQL Server 8.0\my.ini'
$old = 'C:\ProgramData\MySQL\MySQL Server 8.0\Data'
$new = 'D:\MySQL\Data'
$latin1 = [Text.Encoding]::GetEncoding(28591) # lê e grava os bytes do my.ini sem mudar nada além da linha datadir

if (Test-Path $new) { throw "$new já existe. Confira essa pasta antes de rodar de novo." }
$text = [IO.File]::ReadAllText($ini, $latin1)
if ($text -notmatch '(?m)^\s*datadir\s*=') { throw 'Não achei a linha datadir no my.ini. Nada foi alterado.' }
Copy-Item $ini "$ini.antes-D.bak" -Force

Write-Host 'Parando o MySQL...'
Stop-Service MySQL80
robocopy $old $new /E /COPY:DAT /DCOPY:T /R:1 /W:1 /NFL /NDL /NJH /NJS | Out-Null
if ($LASTEXITCODE -ge 8) { Start-Service MySQL80; throw "Falha ao copiar (robocopy $LASTEXITCODE). O MySQL continua no C:." }
# O serviço roda como NetworkService: precisa de controle total na pasta nova.
icacls 'D:\MySQL' /grant 'NT AUTHORITY\NetworkService:(OI)(CI)F' /T /Q | Out-Null

[IO.File]::WriteAllText($ini, ($text -replace '(?m)^\s*datadir\s*=.*$', 'datadir=D:/MySQL/Data'), $latin1)
Write-Host 'Ligando o MySQL com a pasta nova...'
try { Start-Service MySQL80; Start-Sleep 3; if ((Get-Service MySQL80).Status -ne 'Running') { throw 'parado' } }
catch {
  Copy-Item "$ini.antes-D.bak" $ini -Force; Start-Service MySQL80
  throw "O MySQL não subiu em D:. O my.ini antigo voltou e ele está rodando no C: de novo. Veja o log em $new\*.err"
}
Write-Host "Pronto: o MySQL agora usa $new."
Write-Host "Quando o site estiver funcionando, você pode apagar a pasta antiga: $old"
