# Common.ps1 — caminhos e utilitarios compartilhados pelos demais scripts.
# Dot-source este arquivo:  . "$PSScriptRoot\Common.ps1"

$ErrorActionPreference = 'Stop'

# Raiz do projeto = pasta pai de scripts\
$ProjRoot   = Split-Path -Parent $PSScriptRoot

$SrcProj    = Join-Path $ProjRoot 'src\CopyNames\CopyNames.csproj'
$PublishDir = Join-Path $ProjRoot 'build\publish'
$Layout     = Join-Path $ProjRoot 'build\layout'
$StubBuild  = Join-Path $ProjRoot 'build\stub'
$StubC      = Join-Path $ProjRoot 'package\stub\stub.c'
$Manifest   = Join-Path $ProjRoot 'package\AppxManifest.xml'
$Dist       = Join-Path $ProjRoot 'dist'
$Msix       = Join-Path $Dist 'CopyNames.msix'
$Cer        = Join-Path $Dist 'CopyNamesDev.cer'
$Pfx        = Join-Path $ProjRoot 'build\CopyNamesDev.pfx'

$Publisher    = 'CN=CopyNamesDev'          # DEVE bater com Identity/@Publisher no manifesto
$PackageName  = 'CopiarNomes.MenuModerno'  # DEVE bater com Identity/@Name no manifesto
$PfxPassword  = 'CopyNames!Dev123'         # senha do pfx de DEV (apenas local)

# RID conforme a arquitetura da maquina
$Rid = switch ([System.Runtime.InteropServices.RuntimeInformation]::ProcessArchitecture) {
    'Arm64' { 'win-arm64' }
    default { 'win-x64' }
}

function Test-Admin {
    $id = [Security.Principal.WindowsIdentity]::GetCurrent()
    (New-Object Security.Principal.WindowsPrincipal($id)).IsInRole(
        [Security.Principal.WindowsBuiltinRole]::Administrator)
}

function Find-VcVars {
    # 1) via vswhere
    $vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vswhere) {
        $path = & $vswhere -latest -prerelease -products * `
            -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 `
            -property installationPath 2>$null | Select-Object -First 1
        if ($path) {
            $vc = Join-Path $path 'VC\Auxiliary\Build\vcvars64.bat'
            if (Test-Path $vc) { return $vc }
        }
    }
    # 2) varredura de locais conhecidos
    $cand = Get-ChildItem -Path `
        "C:\Program Files\Microsoft Visual Studio\2022", `
        "C:\Program Files (x86)\Microsoft Visual Studio\2022" `
        -Filter vcvars64.bat -Recurse -ErrorAction SilentlyContinue |
        Select-Object -First 1 -ExpandProperty FullName
    if ($cand) { return $cand }
    throw "vcvars64.bat nao encontrado. Instale o 'Desktop development with C++' (VS Build Tools)."
}

function Find-SdkTool([string]$Name) {
    $arch = if ($Rid -eq 'win-arm64') { 'arm64' } else { 'x64' }
    $tool = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin" -Recurse -Filter "$Name.exe" `
        -ErrorAction SilentlyContinue |
        Where-Object FullName -match "\\$arch\\" |
        Sort-Object FullName -Descending | Select-Object -First 1 -ExpandProperty FullName
    if (-not $tool) { throw "$Name.exe nao encontrado (Windows SDK ausente)." }
    return $tool
}

# Executa um comando dentro do ambiente do Visual Studio (vcvars64).
function Invoke-VsDev([string]$CommandLine) {
    $vcvars = Find-VcVars
    $env:PATH = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer;$env:PATH"
    & cmd /c "`"$vcvars`" >nul && $CommandLine"
    if ($LASTEXITCODE -ne 0) { throw "Comando falhou (exit $LASTEXITCODE): $CommandLine" }
}
