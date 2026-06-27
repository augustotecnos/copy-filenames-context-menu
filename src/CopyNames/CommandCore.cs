using System.Runtime.InteropServices;
using CopyNames.Interop;

namespace CopyNames;

/// <summary>
/// Lógica compartilhada pelos dois itens de menu (com/sem extensão).
/// </summary>
internal static class CommandCore
{
    public const int S_OK = 0;
    public const int E_NOTIMPL = unchecked((int)0x80004001);
    public const int E_FAIL = unchecked((int)0x80004005);
    public const int E_OUTOFMEMORY = unchecked((int)0x8007000E);

    // SIGDN_PARENTRELATIVEPARSING → nome relativo ao pai, ex.: "relatorio.pdf"
    private const int SIGDN_PARENTRELATIVEPARSING = unchecked((int)0x80018001);

    /// <summary>Aloca a string de título COM (liberada pelo Explorer).</summary>
    public static int Title(string text, out nint ppszName)
    {
        ppszName = Marshal.StringToCoTaskMemUni(text);
        return ppszName == 0 ? E_OUTOFMEMORY : S_OK;
    }

    /// <summary>Lê a seleção e copia os nomes (com ou sem extensão) para a área de transferência.</summary>
    public static int Copy(IShellItemArray? array, bool includeExtension)
    {
        try
        {
            if (array is null)
                return S_OK;

            if (array.GetCount(out uint count) != S_OK || count == 0)
                return S_OK;

            var names = new List<string>((int)count);
            for (uint i = 0; i < count; i++)
            {
                if (array.GetItemAt(i, out IShellItem item) != S_OK || item is null)
                    continue;

                if (item.GetDisplayName(SIGDN_PARENTRELATIVEPARSING, out nint pName) == S_OK && pName != 0)
                {
                    string? name = Marshal.PtrToStringUni(pName);
                    Marshal.FreeCoTaskMem(pName);
                    if (!string.IsNullOrEmpty(name))
                        names.Add(includeExtension ? name : StripExtension(name));
                }
            }

            if (names.Count == 0)
                return S_OK;

            return Clipboard.SetText(string.Join("\r\n", names)) ? S_OK : E_FAIL;
        }
        catch
        {
            // Nunca propagar exceção através da fronteira COM.
            return E_FAIL;
        }
    }

    /// <summary>
    /// Remove a última extensão. Preserva dotfiles (".gitignore") e nomes sem ponto.
    /// </summary>
    private static string StripExtension(string name)
    {
        int dot = name.LastIndexOf('.');
        return dot > 0 ? name.Substring(0, dot) : name;
    }
}
