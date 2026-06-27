# build.ps1 — compila a DLL (Native AOT), monta e ASSINA o pacote MSIX.
# Nao precisa de admin. Saida: dist\CopyNames.msix (assinado) + dist\CopyNamesDev.cer
. "$PSScriptRoot\Common.ps1"

Write-Host "==> Arquitetura alvo: $Rid" -ForegroundColor Cyan

# 1) Pastas
New-Item -ItemType Directory -Force -Path $PublishDir,"$Layout\assets",$StubBuild,$Dist | Out-Null

# 2) Compilar DLL (Native AOT) + stub.exe dentro do ambiente VS
Write-Host "==> Compilando DLL (Native AOT) e stub..." -ForegroundColor Cyan
$publishCmd = "dotnet publish `"$SrcProj`" -r $Rid -c Release -o `"$PublishDir`""
$stubCmd    = "cd /d `"$StubBuild`" && cl /nologo `"$StubC`" /Fe:`"$Layout\stub.exe`" /link /SUBSYSTEM:WINDOWS"
Invoke-VsDev "$publishCmd && $stubCmd"

$dll = Join-Path $PublishDir 'CopyNames.dll'
if (-not (Test-Path $dll)) { throw "DLL nao gerada: $dll" }

# 3) Assets (quadrados solidos — placeholders validos para MSIX)
Write-Host "==> Gerando assets..." -ForegroundColor Cyan
Add-Type -AssemblyName System.Drawing
function New-Square($path,$size){
    $bmp = New-Object System.Drawing.Bitmap($size,$size)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.Clear([System.Drawing.Color]::FromArgb(255,0,120,215))
    $g.Dispose(); $bmp.Save($path,[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
}
New-Square "$Layout\assets\Square44x44Logo.png"   44
New-Square "$Layout\assets\Square150x150Logo.png" 150
New-Square "$Layout\assets\StoreLogo.png"         50

# 4) Copiar payload para o layout
Copy-Item $dll      "$Layout\CopyNames.dll"   -Force
Copy-Item $Manifest "$Layout\AppxManifest.xml" -Force

# 5) Empacotar
Write-Host "==> Empacotando (MakeAppx)..." -ForegroundColor Cyan
$makeappx = Find-SdkTool 'makeappx'
& $makeappx pack /o /d $Layout /p $Msix | Out-Null
if ($LASTEXITCODE -ne 0) { throw "MakeAppx falhou ($LASTEXITCODE)" }

# 6) Certificado de DEV (reusa se ja existir pelo Subject)
Write-Host "==> Certificado + assinatura..." -ForegroundColor Cyan
$cert = Get-ChildItem Cert:\CurrentUser\My | Where-Object Subject -eq $Publisher | Select-Object -First 1
if (-not $cert) {
    $cert = New-SelfSignedCertificate -Type Custom -Subject $Publisher `
        -KeyUsage DigitalSignature -FriendlyName "CopyNamesDev (sideload)" `
        -CertStoreLocation "Cert:\CurrentUser\My" `
        -TextExtension @("2.5.29.37={text}1.3.6.1.5.5.7.3.3","2.5.29.19={text}Subject Type:End Entity")
}
$sp = ConvertTo-SecureString -String $PfxPassword -Force -AsPlainText
Export-PfxCertificate -Cert $cert -FilePath $Pfx -Password $sp | Out-Null
Export-Certificate    -Cert $cert -FilePath $Cer | Out-Null

# 7) Assinar
$signtool = Find-SdkTool 'signtool'
& $signtool sign /fd SHA256 /f $Pfx /p $PfxPassword $Msix
if ($LASTEXITCODE -ne 0) { throw "SignTool falhou ($LASTEXITCODE)" }

Write-Host ""
Write-Host "OK! Pacote assinado:" -ForegroundColor Green
Write-Host "  $Msix"
Write-Host "Proximo passo (como admin):  .\scripts\install.ps1" -ForegroundColor Yellow
