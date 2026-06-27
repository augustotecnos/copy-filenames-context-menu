namespace CopyNames;

internal static class Guids
{
    // Unico CLSID registrado: o item-pai "Copiar nomes" (com submenu).
    // DEVE bater com o Clsid no AppxManifest.xml. Os subcomandos (com/sem
    // extensao) sao criados em runtime e NAO precisam de CLSID.
    internal static readonly Guid CLSID_CopyNamesMenu =
        new("57A52825-73E2-4B6A-A4AB-9B8B6B41A1C6");
}
