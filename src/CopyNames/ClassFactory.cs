using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CopyNames.Interop;

namespace CopyNames;

/// <summary>Fábrica COM que cria a instância do comando informado por <paramref name="create"/>.</summary>
[GeneratedComClass]
internal sealed partial class ClassFactory(Func<object> create) : IClassFactory
{
    private const int S_OK = 0;
    private const int CLASS_E_NOAGGREGATION = unchecked((int)0x80040110);

    public int CreateInstance(nint pUnkOuter, in Guid riid, out nint ppvObject)
    {
        ppvObject = 0;
        if (pUnkOuter != 0)
            return CLASS_E_NOAGGREGATION;

        object command = create();
        nint unk = Exports.ComWrappers.GetOrCreateComInterfaceForObject(command, CreateComInterfaceFlags.None);
        Guid iid = riid;
        int hr = Marshal.QueryInterface(unk, ref iid, out ppvObject);
        Marshal.Release(unk);
        return hr;
    }

    public int LockServer(bool fLock) => S_OK;
}
