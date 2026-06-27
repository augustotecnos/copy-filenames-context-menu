# Copiar nomes de arquivos — item no menu moderno do Windows 11

**Data:** 2026-06-21
**Status:** Implementado — DLL COM verificada em runtime (build/test/runtime_test.cpp).
Falta apenas a instalação do MSIX (exige admin/UAC) e o teste visual no Explorer.

## Objetivo

Selecionar arquivos (e pastas) no Windows Explorer e, com um clique no
**menu de contexto moderno do Windows 11**, copiar os **nomes com extensão**
(um por linha) para a área de transferência.

## Decisões (aprovadas)

1. **Onde aparece:** menu de contexto **moderno** do Win11 (o compacto, não o
   clássico de "Mostrar mais opções").
2. **Como entra no menu:** app empacotado **MSIX** que registra um handler COM
   `IExplorerCommand` — único caminho suportado pela Microsoft para o menu moderno.
3. **Linguagem da DLL:** C# **.NET 8/9 com Native AOT** + `[GeneratedComInterface]`.
   Gera DLL nativa real; evita o problema histórico de CLR carregado no Explorer.
4. **Motor de cópia:** **nativo na DLL** (sem chamar PowerShell em runtime).
   Instantâneo, sem flash de console, sem `ExecutionPolicy`.
5. **Papel do PowerShell:** automação de **build, certificado, empacotamento,
   assinatura, instalação e desinstalação**.
6. **Formato copiado:** um nome por linha; arquivos e pastas; múltiplos de uma vez.
7. **Submenu** (revisão pós-design): item-pai "Copiar nomes" com subitens
   "Com extensão" / "Sem extensão" via `IExplorerCommand::EnumSubCommands`
   (flag `ECF_HASSUBCOMMANDS`). Apenas 1 CLSID registrado; os subcomandos são
   criados em runtime. Lógica compartilhada em `CommandCore.Copy(array, includeExtension)`.

## Arquitetura

```
Explorer (seleção)
   │  invoca o verb COM do menu moderno
   ▼
SurrogateServer (dllhost) carrega CopyNames.dll
   │  DllGetClassObject(CLSID) → IClassFactory → CopyNamesCommand
   ▼
IExplorerCommand.Invoke(IShellItemArray)
   │  para cada IShellItem: GetDisplayName(SIGDN_PARENTRELATIVEPARSING) → "nome.ext"
   │  junta com CRLF
   ▼
Área de transferência (SetClipboardData CF_UNICODETEXT)
```

## Componentes

### 1. DLL da shell extension — `src/CopyNames/`
- `Interop/ComInterfaces.cs` — `[GeneratedComInterface]` de `IClassFactory`,
  `IExplorerCommand`, `IShellItemArray`, `IShellItem`; enums `SIGDN`,
  `EXPCMDSTATE`, `EXPCMDFLAGS`. **Ordem dos métodos = ordem do vtable COM.**
- `Interop/Clipboard.cs` — P/Invokes `OpenClipboard`, `EmptyClipboard`,
  `SetClipboardData`, `GlobalAlloc`, `GlobalLock/Unlock`, `CloseClipboard`.
- `CopyNamesCommand.cs` — implementa `IExplorerCommand`:
  - `GetTitle` → "Copiar nomes"; `GetIcon` → ícone; `GetState` → `ECS_ENABLED`;
    `GetFlags` → `ECF_DEFAULT`; `GetToolTip`/`GetCanonicalName`/`EnumSubCommands`
    → `E_NOTIMPL`/vazio.
  - `Invoke` → lê `IShellItemArray`, monta a lista de nomes, copia.
- `ClassFactory.cs` — `IClassFactory.CreateInstance/LockServer`.
- `Exports.cs` — `[UnmanagedCallersOnly]` `DllGetClassObject`, `DllCanUnloadNow`,
  usando `StrategyBasedComWrappers` para expor a CCW.
- `CopyNames.csproj` — `PublishAot=true`, `NativeLib=Shared`, `net9.0-windows`,
  `win-x64`.

### 2. Pacote MSIX — `package/`
- `AppxManifest.xml`:
  - `Identity` (Publisher = CN do certificado autoassinado).
  - `com:Extension windows.comServer` → `com:SurrogateServer` →
    `com:Class Id="{CLSID}" Path="CopyNames.dll" ThreadingModel="STA"`.
  - `desktop4:Extension windows.fileExplorerContextMenus` →
    `desktop5:ItemType Type="*"` e `Type="Directory"` →
    `desktop5:Verb Id="CopyNames" Clsid="{CLSID}"`.
  - `rescap:Capability Name="runFullTrust"`.
- `assets/` — logos PNG mínimos (Square44x44, Square150x150) gerados por script.

### 3. Automação PowerShell — `scripts/`
- `00-check-prereqs.ps1` — .NET SDK, MSVC/Windows SDK (MakeAppx, SignTool), Win11.
- `01-build.ps1` — `dotnet publish -r win-x64 -c Release` (Native AOT) → DLL.
- `02-make-cert.ps1` — `New-SelfSignedCertificate` (CN = Publisher) + import em
  `LocalMachine\TrustedPeople` e `Root` (requer admin).
- `03-pack-sign-install.ps1` — monta layout, `MakeAppx pack`, `SignTool sign`,
  `Add-AppxPackage`, reinicia o Explorer.
- `gen-assets.ps1` — gera os PNGs.
- `install.ps1` — orquestra 00→03. `uninstall.ps1` — `Remove-AppxPackage`.

## Constantes-chave

- CLSID do handler: GUID fixo gerado no projeto.
- `SIGDN_PARENTRELATIVEPARSING = 0x80018001` → nome com extensão.
- `IExplorerCommand` IID `a08ce4d0-fa25-44ab-b57c-c7b1c323e0b9`.
- `IShellItemArray` IID `b63ea76d-1f85-456f-a19c-48159efa858b`.
- `IShellItem` IID `43826d1e-e718-42ee-bc55-a1e261c37bfe`.
- `IClassFactory` IID `00000001-0000-0000-c000-000000000046`.

## Pré-requisitos

- Windows 11 (build 22000+).
- **.NET 8 ou 9 SDK**.
- **VS Build Tools** com workload *Desktop development with C++* (linker do
  Native AOT) — também fornece `MakeAppx.exe` e `SignTool.exe` via Windows SDK.

## Teste / verificação

1. `00-check-prereqs.ps1` passa.
2. `01-build.ps1` compila a DLL sem erros.
3. Após instalar: selecionar arquivos no Explorer → menu moderno mostra
   "Copiar nomes" → clicar → colar mostra os nomes com extensão, um por linha.
4. Testar 1 arquivo, vários arquivos, e pastas.

## Riscos

- **Toolchain ausente:** sem MSVC/Windows SDK não há build. Mitigado pelo
  `00-check-prereqs.ps1` com instruções de instalação.
- **Ordem de vtable:** erro de ordem dos métodos quebra a chamada COM. Mitigado
  seguindo a ordem canônica do `shobjidl_core.h`.
- **Confiança do certificado:** o MSIX só instala se o certificado autoassinado
  estiver confiável na máquina. Tratado no `02-make-cert.ps1`.

## Fora de escopo

- Publicação na Microsoft Store / certificado de produção.
- Formatos alternativos (caminho completo, sem extensão) — pode virar variação futura.
- Menu clássico / "Enviar para".
```