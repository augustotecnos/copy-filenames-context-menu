using System.Runtime.InteropServices;

namespace CopyNames.Interop;

/// <summary>Copia texto Unicode para a área de transferência via Win32.</summary>
internal static unsafe partial class Clipboard
{
    private const uint CF_UNICODETEXT = 13;
    private const uint GMEM_MOVEABLE = 0x0002;

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool OpenClipboard(nint hWndNewOwner);

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool EmptyClipboard();

    [LibraryImport("user32.dll", SetLastError = true)]
    private static partial nint SetClipboardData(uint uFormat, nint hMem);

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool CloseClipboard();

    [LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial nint GlobalAlloc(uint uFlags, nuint dwBytes);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial nint GlobalLock(nint hMem);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GlobalUnlock(nint hMem);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial nint GlobalFree(nint hMem);

    public static bool SetText(string text)
    {
        text ??= string.Empty;

        if (!OpenClipboard(0))
            return false;

        try
        {
            EmptyClipboard();

            int byteCount = (text.Length + 1) * sizeof(char);
            nint hMem = GlobalAlloc(GMEM_MOVEABLE, (nuint)byteCount);
            if (hMem == 0)
                return false;

            nint dst = GlobalLock(hMem);
            if (dst == 0)
            {
                GlobalFree(hMem);
                return false;
            }

            try
            {
                fixed (char* src = text)
                {
                    Buffer.MemoryCopy(src, (void*)dst, byteCount, (long)text.Length * sizeof(char));
                    ((char*)dst)[text.Length] = '\0';
                }
            }
            finally
            {
                GlobalUnlock(hMem);
            }

            if (SetClipboardData(CF_UNICODETEXT, hMem) == 0)
            {
                // A área de transferência não assumiu a posse: liberamos nós mesmos.
                GlobalFree(hMem);
                return false;
            }

            // Sucesso: a área de transferência agora é dona de hMem.
            return true;
        }
        finally
        {
            CloseClipboard();
        }
    }
}
