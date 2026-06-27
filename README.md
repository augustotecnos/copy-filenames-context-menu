<div align="center">

# 📋 Copy Filenames — Windows 11 Context Menu

### Copy the names of your selected files — **with or without extension** — straight to the clipboard, right from the **modern Windows 11 right‑click menu**.

<br/>

![Windows 11](https://img.shields.io/badge/Windows%2011-0078D6?style=for-the-badge&logo=windows11&logoColor=white)
![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET%208%20Native%20AOT-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![MSIX](https://img.shields.io/badge/MSIX-0078D6?style=for-the-badge)
![PowerShell](https://img.shields.io/badge/PowerShell-5391FE?style=for-the-badge&logo=powershell&logoColor=white)

[![License: MIT](https://img.shields.io/github/license/augustotecnos/copy-filenames-context-menu?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/augustotecnos/copy-filenames-context-menu?style=flat-square&color=success)](../../releases/latest)
[![Stars](https://img.shields.io/github/stars/augustotecnos/copy-filenames-context-menu?style=flat-square)](../../stargazers)
[![Made with ❤ in Brazil](https://img.shields.io/badge/Made%20with%20%E2%9D%A4%20in-Brazil-009C3B?style=flat-square)](#-português)

<br/>

```text
🖱️  Right‑click your files ▸  Copiar nomes ▸ ┌─ Com extensão  →  report.pdf · sheet.xlsx · photo.jpg
                                             └─ Sem extensão  →  report     · sheet      · photo
```

<sub>Labels ship in Portuguese (`Copiar nomes` = *Copy names*) and are a one‑line change away from any language — see&nbsp;[Customize](#-customize).</sub>

</div>

---

## ✨ Why this exists

Windows 11 has a sleek **modern context menu** — but it's locked down. You **cannot** add items to it with a registry tweak or a `.reg`/PowerShell script; those only reach the old *“Show more options”* menu. The only supported way in is a **packaged app that implements a COM `IExplorerCommand` handler**.

So this project does it *properly*:

- 🧩 a tiny **native shell extension** written in **C# with .NET Native AOT** (no CLR loaded inside Explorer — fast and safe),
- 📦 wrapped in a signed **MSIX** package that registers the menu item,
- ⚡ everything copied **natively in‑process** — no console flash, no `ExecutionPolicy` headaches,
- 🛠️ with **PowerShell scripts** that build, sign, install and uninstall it in one command.

## 🎯 Features

- ✅ Adds **“Copiar nomes”** to the **modern** Win11 menu, with a submenu: **Com extensão** / **Sem extensão**
- ✅ Works on **one or many** selected files **and folders**, all at once
- ✅ Names are copied **one per line**, ready to paste anywhere
- ✅ **Unicode‑safe** (accents, spaces, emoji in filenames)
- ✅ **Smart extension stripping** — keeps dotfiles like `.gitignore` intact
- ✅ 100% **native**, no third‑party shell replacers, no background process
- ✅ Fully **open source** (MIT)

---

## 🚀 Install (no build required)

> **Requires:** Windows 11 (build 22000+). Takes about a minute.

1. Go to the [**latest release**](../../releases/latest) and download both files:
   - `CopyNames.msix`
   - `CopyNamesDev.cer`
2. Open **PowerShell as Administrator** in your downloads folder and run:

   ```powershell
   # Trust the (self‑signed) developer certificate, then install
   Import-Certificate -FilePath .\CopyNamesDev.cer -CertStoreLocation Cert:\LocalMachine\TrustedPeople
   Add-AppxPackage    -Path     .\CopyNames.msix
   ```
3. Restart Explorer (or just reboot once) — then right‑click any file ▸ **Copiar nomes**. 🎉

<details>
<summary>🔐 Why a certificate? (read me)</summary>

MSIX packages must be **signed** to install. This release is signed with a **self‑signed developer certificate**, so you trust it manually (step 2). It is *not* a certificate from a trusted authority — if you'd rather not trust an external cert, **[build it yourself](#-build-from-source)** in two commands. Your call. 👍

</details>

### Uninstall

```powershell
Get-AppxPackage -Name CopiarNomes.MenuModerno | Remove-AppxPackage
```

---

## 🛠️ Build from source

Prefer to compile it yourself (recommended if you don't want to trust the prebuilt cert)?

**Prerequisites**
- [.NET SDK 8+](https://dotnet.microsoft.com/download) — `winget install Microsoft.DotNet.SDK.8`
- [VS Build Tools 2022](https://visualstudio.microsoft.com/downloads/) with the **Desktop development with C++** workload (provides the Native AOT linker, `MakeAppx` & `SignTool`) — `winget install Microsoft.VisualStudio.2022.BuildTools`

**Build & install**
```powershell
git clone https://github.com/augustotecnos/copy-filenames-context-menu.git
cd copy-filenames-context-menu

.\scripts\00-check-prereqs.ps1   # verify your toolchain
.\scripts\build.ps1              # compile + package + sign  (no admin)
.\scripts\install.ps1            # trust cert + install + restart Explorer (UAC)
```

That's it. To remove later: `.\scripts\uninstall.ps1`.

---

## 🧩 How it works

```text
Explorer (your selection)
   │  click ▸ Copiar nomes ▸ Com/Sem extensão
   ▼
COM surrogate (dllhost) loads CopyNames.dll
   DllGetClassObject(CLSID) ▸ IClassFactory ▸ CopyNamesMenuCommand (parent)
   GetFlags = ECF_HASSUBCOMMANDS ▸ EnumSubCommands ▸ "Com extensão" / "Sem extensão"
   subcommand.Invoke(IShellItemArray)
      each item ▸ GetDisplayName(SIGDN_PARENTRELATIVEPARSING) = "name.ext"
      (without extension: strip the last extension)
      ▸ SetClipboardData(CF_UNICODETEXT)
```

```text
src/CopyNames/              native shell extension (C#, Native AOT)
  Interop/ComInterfaces.cs    IExplorerCommand, IEnumExplorerCommand, IShellItem(Array)
  Interop/Clipboard.cs        clipboard write (Win32)
  Submenu.cs                  parent "Copiar nomes" + subcommand enumerator
  CopyNamesCommand.cs         subcommands "Com extensão" / "Sem extensão"
  CommandCore.cs              shared copy logic
  ClassFactory.cs, Exports.cs COM plumbing (DllGetClassObject, …)
package/   AppxManifest.xml + a minimal stub.exe required by MSIX
scripts/   check-prereqs · build · install · uninstall
```

## 🎨 Customize

| Want to… | Change |
| --- | --- |
| **Rename the menu / submenu** (e.g. to English) | `GetTitle` in `Submenu.cs` (parent) and `CopyNamesCommand.cs` (sub‑items) |
| **Copy full paths** instead of names | swap `SIGDN_PARENTRELATIVEPARSING` → `SIGDN_DESKTOPABSOLUTEPARSING` in `CommandCore.cs` |
| **Add another sub‑item** | add a factory to `SubCommandEnumerator.Factories` in `Submenu.cs` + a command class |
| **Limit to a file type** | in `AppxManifest.xml`, set `desktop5:ItemType Type=".pdf"` |

After any change: `.\scripts\build.ps1` then `.\scripts\install.ps1`.

## ❓ FAQ

**The menu item didn't appear right after installing.**
Restart `explorer.exe` (the installer does this) or reboot once — MSIX shell extensions need Explorer to reload its handlers.

**Does it show in the *old* “Show more options” menu too?**
Yes, Windows mirrors it there automatically.

**Is there a background process / does it slow down Explorer?**
No. The handler is loaded on demand by a COM surrogate only when you open the menu.

## 🤝 Contributing

Issues and PRs are welcome! Ideas: an icon for the menu item, more copy formats (full path, JSON, quoted), localization, a properly code‑signed release.

## 📄 License

[MIT](LICENSE) © Augusto Mateus

---

## 🇧🇷 Português

Adiciona o item **“Copiar nomes”** ao **menu de contexto moderno do Windows 11**, com um submenu de duas opções: **Com extensão** e **Sem extensão**. Selecione um ou vários arquivos (ou pastas), clique com o botão direito e os nomes vão para a área de transferência, um por linha.

O menu moderno do Win11 **não aceita** itens via registro/PowerShell — só via um app empacotado (MSIX) com um handler COM `IExplorerCommand`. Por isso aqui temos uma **DLL nativa** (C# + .NET Native AOT), um **pacote MSIX assinado**, e **scripts PowerShell** que fazem build/instalação/desinstalação.

**Instalar (sem compilar):** baixe `CopyNames.msix` + `CopyNamesDev.cer` na [última release](../../releases/latest) e, no **PowerShell como Administrador**:

```powershell
Import-Certificate -FilePath .\CopyNamesDev.cer -CertStoreLocation Cert:\LocalMachine\TrustedPeople
Add-AppxPackage    -Path     .\CopyNames.msix
```

Reinicie o Explorer e pronto: botão direito ▸ **Copiar nomes**. Para compilar do zero, veja [Build from source](#-build-from-source). Para remover: `.\scripts\uninstall.ps1`.

<div align="center"><sub>Se este projeto te ajudou, deixe uma ⭐ — ajuda outras pessoas a encontrarem.</sub></div>
