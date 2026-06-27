using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CopyNames.Interop;

namespace CopyNames;

/// <summary>
/// Item-pai "Copiar nomes": não copia nada diretamente; expõe um submenu
/// com os dois subcomandos via EnumSubCommands.
/// </summary>
[GeneratedComClass]
internal sealed partial class CopyNamesMenuCommand : IExplorerCommand
{
    private const int ECF_HASSUBCOMMANDS = 0x1; // EXPCMDFLAGS

    public int GetTitle(nint psiItemArray, out nint ppszName) =>
        CommandCore.Title("Copiar nomes", out ppszName);

    public int GetIcon(nint psiItemArray, out nint ppszIcon) { ppszIcon = 0; return CommandCore.E_NOTIMPL; }
    public int GetToolTip(nint psiItemArray, out nint ppszInfotip) { ppszInfotip = 0; return CommandCore.E_NOTIMPL; }
    public int GetCanonicalName(out Guid pguidCommandName) { pguidCommandName = Guid.Empty; return CommandCore.S_OK; }
    public int GetState(nint psiItemArray, bool fOkToBeSlow, out int pCmdState) { pCmdState = 0; return CommandCore.S_OK; }

    // O pai não executa ação própria — o submenu cuida disso.
    public int Invoke(IShellItemArray? psiItemArray, nint pbc) => CommandCore.S_OK;

    public int GetFlags(out int pFlags) { pFlags = ECF_HASSUBCOMMANDS; return CommandCore.S_OK; }

    public int EnumSubCommands(out nint ppEnum)
    {
        var en = new SubCommandEnumerator();
        nint unk = Exports.ComWrappers.GetOrCreateComInterfaceForObject(en, CreateComInterfaceFlags.None);
        Guid iid = ComIids.IEnumExplorerCommand;
        int hr = Marshal.QueryInterface(unk, ref iid, out ppEnum);
        Marshal.Release(unk);
        return hr;
    }
}

/// <summary>Enumera os subcomandos: "Com extensão" e "Sem extensão".</summary>
[GeneratedComClass]
internal sealed partial class SubCommandEnumerator : IEnumExplorerCommand
{
    private static readonly Func<object>[] Factories =
    {
        static () => new CopyNamesWithExtCommand(),
        static () => new CopyNamesNoExtCommand(),
    };

    private int _index;

    public int Next(uint celt, nint pUICommand, nint pceltFetched)
    {
        uint fetched = 0;
        Guid iidCmd = ComIids.IExplorerCommand;
        while (fetched < celt && _index < Factories.Length)
        {
            object child = Factories[_index++]();
            nint unk = Exports.ComWrappers.GetOrCreateComInterfaceForObject(child, CreateComInterfaceFlags.None);
            int hr = Marshal.QueryInterface(unk, ref iidCmd, out nint cmd);
            Marshal.Release(unk);
            if (hr < 0) break;

            Marshal.WriteIntPtr(pUICommand, (int)(fetched * (uint)IntPtr.Size), cmd);
            fetched++;
        }

        if (pceltFetched != 0)
            Marshal.WriteInt32(pceltFetched, (int)fetched);

        return fetched == celt ? CommandCore.S_OK : 1; // S_OK / S_FALSE
    }

    public int Skip(uint celt) { _index += (int)celt; return CommandCore.S_OK; }
    public int Reset() { _index = 0; return CommandCore.S_OK; }
    public int Clone(out nint ppenum) { ppenum = 0; return CommandCore.E_NOTIMPL; }
}

internal static class ComIids
{
    internal static readonly Guid IExplorerCommand = new("a08ce4d0-fa25-44ab-b57c-c7b1c323e0b9");
    internal static readonly Guid IEnumExplorerCommand = new("a88826f8-186f-4987-aade-ea0cef8fbfe8");
}
