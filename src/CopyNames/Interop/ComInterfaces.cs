using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace CopyNames.Interop;

// IMPORTANTE: a ordem dos métodos em cada interface DEVE seguir exatamente a
// ordem do vtable COM (shobjidl_core.h / unknwn.h). Reordenar quebra a chamada.

[GeneratedComInterface]
[Guid("00000001-0000-0000-C000-000000000046")]
internal partial interface IClassFactory
{
    [PreserveSig] int CreateInstance(nint pUnkOuter, in Guid riid, out nint ppvObject);
    [PreserveSig] int LockServer([MarshalAs(UnmanagedType.Bool)] bool fLock);
}

[GeneratedComInterface]
[Guid("a08ce4d0-fa25-44ab-b57c-c7b1c323e0b9")]
internal partial interface IExplorerCommand
{
    [PreserveSig] int GetTitle(nint psiItemArray, out nint ppszName);
    [PreserveSig] int GetIcon(nint psiItemArray, out nint ppszIcon);
    [PreserveSig] int GetToolTip(nint psiItemArray, out nint ppszInfotip);
    [PreserveSig] int GetCanonicalName(out Guid pguidCommandName);
    [PreserveSig] int GetState(nint psiItemArray, [MarshalAs(UnmanagedType.Bool)] bool fOkToBeSlow, out int pCmdState);
    [PreserveSig] int Invoke(IShellItemArray? psiItemArray, nint pbc);
    [PreserveSig] int GetFlags(out int pFlags);
    [PreserveSig] int EnumSubCommands(out nint ppEnum);
}

[GeneratedComInterface]
[Guid("b63ea76d-1f85-456f-a19c-48159efa858b")]
internal partial interface IShellItemArray
{
    [PreserveSig] int BindToHandler(nint pbc, nint rbhid, nint riid, out nint ppvOut);
    [PreserveSig] int GetPropertyStore(int flags, nint riid, out nint ppv);
    [PreserveSig] int GetPropertyDescriptionList(nint keyType, nint riid, out nint ppv);
    [PreserveSig] int GetAttributes(int dwAttribFlags, uint sfgaoMask, out uint psfgaoAttribs);
    [PreserveSig] int GetCount(out uint pdwNumItems);
    [PreserveSig] int GetItemAt(uint dwIndex, out IShellItem ppsi);
    [PreserveSig] int EnumItems(out nint ppenumShellItems);
}

[GeneratedComInterface]
[Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe")]
internal partial interface IShellItem
{
    [PreserveSig] int BindToHandler(nint pbc, nint rbhid, nint riid, out nint ppv);
    [PreserveSig] int GetParent(out nint ppsi);
    [PreserveSig] int GetDisplayName(int sigdnName, out nint ppszName);
    [PreserveSig] int GetAttributes(uint sfgaoMask, out uint psfgaoAttribs);
    [PreserveSig] int Compare(nint psi, uint hint, out int piOrder);
}

// Enumerador dos subcomandos de um item de menu com ECF_HASSUBCOMMANDS.
// pUICommand e pceltFetched sao ponteiros crus: pceltFetched pode ser NULL
// quando celt==1, por isso nao usamos 'out' (evita AV ao escrever em NULL).
[GeneratedComInterface]
[Guid("a88826f8-186f-4987-aade-ea0cef8fbfe8")]
internal partial interface IEnumExplorerCommand
{
    [PreserveSig] int Next(uint celt, nint pUICommand, nint pceltFetched);
    [PreserveSig] int Skip(uint celt);
    [PreserveSig] int Reset();
    [PreserveSig] int Clone(out nint ppenum);
}
