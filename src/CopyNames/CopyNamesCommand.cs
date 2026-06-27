using System.Runtime.InteropServices.Marshalling;
using CopyNames.Interop;

namespace CopyNames;

// Dois handlers IExplorerCommand: um copia COM extensão, outro SEM.
// Toda a lógica vive em CommandCore; aqui só mudam o título e o bool.

/// <summary>Subitem "Com extensão" — ex.: relatorio.pdf</summary>
[GeneratedComClass]
internal sealed partial class CopyNamesWithExtCommand : IExplorerCommand
{
    public int GetTitle(nint psiItemArray, out nint ppszName) =>
        CommandCore.Title("Com extensão", out ppszName);

    public int GetIcon(nint psiItemArray, out nint ppszIcon) { ppszIcon = 0; return CommandCore.E_NOTIMPL; }
    public int GetToolTip(nint psiItemArray, out nint ppszInfotip) { ppszInfotip = 0; return CommandCore.E_NOTIMPL; }
    public int GetCanonicalName(out Guid pguidCommandName) { pguidCommandName = Guid.Empty; return CommandCore.S_OK; }
    public int GetState(nint psiItemArray, bool fOkToBeSlow, out int pCmdState) { pCmdState = 0; return CommandCore.S_OK; }

    public int Invoke(IShellItemArray? psiItemArray, nint pbc) =>
        CommandCore.Copy(psiItemArray, includeExtension: true);

    public int GetFlags(out int pFlags) { pFlags = 0; return CommandCore.S_OK; }
    public int EnumSubCommands(out nint ppEnum) { ppEnum = 0; return CommandCore.E_NOTIMPL; }
}

/// <summary>Subitem "Sem extensão" — ex.: relatorio</summary>
[GeneratedComClass]
internal sealed partial class CopyNamesNoExtCommand : IExplorerCommand
{
    public int GetTitle(nint psiItemArray, out nint ppszName) =>
        CommandCore.Title("Sem extensão", out ppszName);

    public int GetIcon(nint psiItemArray, out nint ppszIcon) { ppszIcon = 0; return CommandCore.E_NOTIMPL; }
    public int GetToolTip(nint psiItemArray, out nint ppszInfotip) { ppszInfotip = 0; return CommandCore.E_NOTIMPL; }
    public int GetCanonicalName(out Guid pguidCommandName) { pguidCommandName = Guid.Empty; return CommandCore.S_OK; }
    public int GetState(nint psiItemArray, bool fOkToBeSlow, out int pCmdState) { pCmdState = 0; return CommandCore.S_OK; }

    public int Invoke(IShellItemArray? psiItemArray, nint pbc) =>
        CommandCore.Copy(psiItemArray, includeExtension: false);

    public int GetFlags(out int pFlags) { pFlags = 0; return CommandCore.S_OK; }
    public int EnumSubCommands(out nint ppEnum) { ppEnum = 0; return CommandCore.E_NOTIMPL; }
}
