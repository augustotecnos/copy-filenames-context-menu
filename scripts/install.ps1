# install.ps1 — confia no certificado de DEV, instala o pacote e reinicia o Explorer.
# Auto-eleva para administrador (necessario para confiar no certificado na maquina).
. "$PSScriptRoot\Common.ps1"

if (-not (Test-Admin)) {
    Write-Host "Elevando para administrador (UAC)..." -ForegroundColor Yellow
    $hostExe = (Get-Process -Id $PID).Path
    Start-Process $hostExe -Verb RunAs -ArgumentList @(
        '-NoProfile','-ExecutionPolicy','Bypass','-File',"`"$PSCommandPath`"")
    return
}

if (-not (Test-Path $Msix)) { throw "Pacote nao encontrado: $Msix. Rode .\scripts\build.ps1 primeiro." }
if (-not (Test-Path $Cer))  { throw "Certificado nao encontrado: $Cer. Rode .\scripts\build.ps1 primeiro." }

Write-Host "==> Confiando no certificado de DEV..." -ForegroundColor Cyan
Import-Certificate -FilePath $Cer -CertStoreLocation Cert:\LocalMachine\TrustedPeople | Out-Null
Import-Certificate -FilePath $Cer -CertStoreLocation Cert:\LocalMachine\Root         | Out-Null

Write-Host "==> Instalando o pacote..." -ForegroundColor Cyan
Add-AppxPackage -Path $Msix

Write-Host "==> Reiniciando o Explorer (necessario para carregar a extensao)..." -ForegroundColor Cyan
Stop-Process -Name explorer -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 1
if (-not (Get-Process -Name explorer -ErrorAction SilentlyContinue)) { Start-Process explorer.exe }

Write-Host ""
Write-Host "Instalado! Selecione arquivos no Explorer, clique com o botao direito" -ForegroundColor Green
Write-Host "e escolha 'Copiar nomes' no menu moderno." -ForegroundColor Green
Write-Host "(Se nao aparecer de imediato, reinicie o PC uma vez.)" -ForegroundColor DarkGray
Read-Host "`nPressione Enter para fechar"
