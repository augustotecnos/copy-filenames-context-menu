using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace CopyNames;

/// <summary>
/// Exports nativos exigidos de um COM in-proc server. O Native AOT exporta
/// métodos [UnmanagedCallersOnly] com EntryPoint como funções C reais.
/// </summary>
internal static unsafe class Exports
{
    // ComWrappers compatível com AOT, usado para expor nossos objetos como CCW.
    internal static readonly StrategyBasedComWrappers ComWrappers = new();

    private const int S_FALSE = 1;
    private const int CLASS_E_CLASSNOTAVAILABLE = unchecked((int)0x80040111);

    [UnmanagedCallersOnly(EntryPoint = "DllGetClassObject")]
    public static int DllGetClassObject(Guid* rclsid, Guid* riid, nint* ppv)
    {
        if (ppv != null)
            *ppv = 0;

        // Apenas o item-pai é registrado; os subcomandos saem via EnumSubCommands.
        if (*rclsid != Guids.CLSID_CopyNamesMenu)
            return CLASS_E_CLASSNOTAVAILABLE;

        var factory = new ClassFactory(static () => new CopyNamesMenuCommand());
        nint unk = ComWrappers.GetOrCreateComInterfaceForObject(factory, CreateComInterfaceFlags.None);
        Guid iid = *riid;
        int hr = Marshal.QueryInterface(unk, ref iid, out nint itf);
        Marshal.Release(unk);

        if (ppv != null)
            *ppv = itf;
        return hr;
    }

    [UnmanagedCallersOnly(EntryPoint = "DllCanUnloadNow")]
    public static int DllCanUnloadNow() => S_FALSE; // mantém o DLL carregado
}
