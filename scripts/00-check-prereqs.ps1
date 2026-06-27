# 00-check-prereqs.ps1 — verifica se o toolchain necessario esta presente.
. "$PSScriptRoot\Common.ps1"

$ok = $true
function Report($name, $cond, $hint) {
    if ($cond) { Write-Host "[ OK ] $name" -ForegroundColor Green }
    else { Write-Host "[FALTA] $name -> $hint" -ForegroundColor Red; $script:ok = $false }
}

Write-Host "Verificando pre-requisitos..." -ForegroundColor Cyan

# Windows 11 (build 22000+)
$build = [System.Environment]::OSVersion.Version.Build
Report "Windows 11 (build >= 22000)  [atual: $build]" ($build -ge 22000) `
    "Este recurso (menu moderno) exige Windows 11."

# .NET SDK 8+
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
$sdkOk = $false
if ($dotnet) {
    $sdkOk = (& dotnet --list-sdks) -match '^[89]\.|^[1-9][0-9]\.'
}
Report ".NET SDK 8 ou superior" ([bool]$sdkOk) `
    "Instale com:  winget install Microsoft.DotNet.SDK.8"

# MSVC + Windows SDK (linker do Native AOT)
$vc = $null
try { $vc = Find-VcVars } catch {}
Report "VS Build Tools (Desktop C++ / vcvars64)" ([bool]$vc) `
    "winget install Microsoft.VisualStudio.2022.BuildTools  (workload 'Desktop development with C++')"

$makeappx = $null; try { $makeappx = Find-SdkTool 'makeappx' } catch {}
Report "Windows SDK (MakeAppx)" ([bool]$makeappx) "Faz parte do workload C++ acima."

$signtool = $null; try { $signtool = Find-SdkTool 'signtool' } catch {}
Report "Windows SDK (SignTool)" ([bool]$signtool) "Faz parte do workload C++ acima."

Write-Host ""
if ($ok) { Write-Host "Tudo certo! Rode:  .\scripts\build.ps1" -ForegroundColor Green }
else { Write-Host "Instale os itens em vermelho e rode novamente." -ForegroundColor Yellow; exit 1 }
