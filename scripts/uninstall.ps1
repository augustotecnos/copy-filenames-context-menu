# uninstall.ps1 — remove o pacote, o certificado de DEV e reinicia o Explorer.
# Auto-eleva para administrador.
. "$PSScriptRoot\Common.ps1"

if (-not (Test-Admin)) {
    Write-Host "Elevando para administrador (UAC)..." -ForegroundColor Yellow
    $hostExe = (Get-Process -Id $PID).Path
    Start-Process $hostExe -Verb RunAs -ArgumentList @(
        '-NoProfile','-ExecutionPolicy','Bypass','-File',"`"$PSCommandPath`"")
    return
}

Write-Host "==> Removendo o pacote..." -ForegroundColor Cyan
Get-AppxPackage -Name $PackageName | Remove-AppxPackage -ErrorAction SilentlyContinue

Write-Host "==> Removendo o certificado de DEV..." -ForegroundColor Cyan
foreach ($store in 'TrustedPeople','Root') {
    Get-ChildItem "Cert:\LocalMachine\$store" -ErrorAction SilentlyContinue |
        Where-Object Subject -eq $Publisher |
        ForEach-Object { Remove-Item $_.PSPath -Force -ErrorAction SilentlyContinue }
}

Write-Host "==> Reiniciando o Explorer..." -ForegroundColor Cyan
Stop-Process -Name explorer -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 1
if (-not (Get-Process -Name explorer -ErrorAction SilentlyContinue)) { Start-Process explorer.exe }

Write-Host "`nDesinstalado." -ForegroundColor Green
Read-Host "Pressione Enter para fechar"
