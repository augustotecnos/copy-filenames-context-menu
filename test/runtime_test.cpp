// runtime_test.cpp — carrega CopyNames.dll diretamente (sem MSIX/Explorer) e
// exercita o fluxo de SUBMENU:
//   pai "Copiar nomes" -> GetFlags (espera ECF_HASSUBCOMMANDS)
//                      -> EnumSubCommands -> itera "Com extensao"/"Sem extensao"
// Para cada subcomando: GetTitle, Invoke e imprime a area de transferencia.
#include <windows.h>
#include <shlobj.h>
#include <shobjidl_core.h>
#include <objbase.h>
#include <stdio.h>

// {57A52825-73E2-4B6A-A4AB-9B8B6B41A1C6} — item-pai "Copiar nomes"
static const CLSID CLSID_Menu =
{ 0x57A52825, 0x73E2, 0x4B6A, { 0xA4,0xAB,0x9B,0x8B,0x6B,0x41,0xA1,0xC6 } };

typedef HRESULT(__stdcall* PFN_DllGetClassObject)(REFCLSID, REFIID, void**);

static void PrintClipboard(const wchar_t* label)
{
    if (OpenClipboard(NULL)) {
        HANDLE hData = GetClipboardData(CF_UNICODETEXT);
        if (hData) {
            wchar_t* t = (wchar_t*)GlobalLock(hData);
            if (t) { wprintf(L"[%s] CLIPBOARD:\n%s\n", label, t); GlobalUnlock(hData); }
        }
        CloseClipboard();
    }
}

int wmain(int argc, wchar_t** argv)
{
    if (argc < 2) { wprintf(L"uso: runtime_test <arquivo1> [arquivo2 ...]\n"); return 2; }
    CoInitializeEx(NULL, COINIT_APARTMENTTHREADED);

    HMODULE h = LoadLibraryW(L"CopyNames.dll");
    if (!h) { wprintf(L"LoadLibrary falhou: %lu\n", GetLastError()); return 1; }
    auto pDGCO = (PFN_DllGetClassObject)GetProcAddress(h, "DllGetClassObject");

    // seleção
    PIDLIST_ABSOLUTE* pidls = (PIDLIST_ABSOLUTE*)CoTaskMemAlloc(sizeof(void*) * (argc - 1));
    UINT n = 0;
    for (int i = 1; i < argc; i++) {
        PIDLIST_ABSOLUTE pidl = NULL;
        if (SUCCEEDED(SHParseDisplayName(argv[i], NULL, &pidl, 0, NULL))) pidls[n++] = pidl;
    }
    IShellItemArray* psia = NULL;
    HRESULT hr = SHCreateShellItemArrayFromIDLists(n, (PCIDLIST_ABSOLUTE_ARRAY)pidls, &psia);
    wprintf(L"SHCreateShellItemArrayFromIDLists 0x%08X (n=%u)\n\n", hr, n);

    // item-pai
    IClassFactory* pcf = NULL;
    hr = pDGCO(CLSID_Menu, IID_IClassFactory, (void**)&pcf);
    if (FAILED(hr) || !pcf) { wprintf(L"DllGetClassObject 0x%08X\n", hr); return 1; }
    IExplorerCommand* parent = NULL;
    hr = pcf->CreateInstance(NULL, IID_IExplorerCommand, (void**)&parent);
    pcf->Release();
    if (FAILED(hr) || !parent) { wprintf(L"CreateInstance 0x%08X\n", hr); return 1; }

    PWSTR ptitle = NULL;
    if (SUCCEEDED(parent->GetTitle(NULL, &ptitle)) && ptitle) { wprintf(L"PAI GetTitle = '%s'\n", ptitle); CoTaskMemFree(ptitle); }

    EXPCMDFLAGS flags = 0;
    parent->GetFlags(&flags);
    wprintf(L"PAI GetFlags = 0x%X  (ECF_HASSUBCOMMANDS=0x%X => %s)\n\n",
        flags, ECF_HASSUBCOMMANDS, (flags & ECF_HASSUBCOMMANDS) ? L"OK" : L"FALHOU");

    // submenu
    IEnumExplorerCommand* pen = NULL;
    hr = parent->EnumSubCommands(&pen);
    wprintf(L"EnumSubCommands 0x%08X\n\n", hr);
    if (SUCCEEDED(hr) && pen) {
        IExplorerCommand* child = NULL;
        ULONG fetched = 0;
        int idx = 0;
        while (pen->Next(1, &child, &fetched) == S_OK && fetched == 1 && child) {
            PWSTR ct = NULL;
            wchar_t label[32];
            swprintf(label, 32, L"SUB%d", idx++);
            if (SUCCEEDED(child->GetTitle(NULL, &ct)) && ct) { wprintf(L"[%s] GetTitle = '%s'\n", label, ct); CoTaskMemFree(ct); }
            HRESULT ih = child->Invoke(psia, NULL);
            wprintf(L"[%s] Invoke 0x%08X\n", label, ih);
            PrintClipboard(label);
            wprintf(L"\n");
            child->Release();
            child = NULL;
        }
        pen->Release();
    }

    parent->Release();
    if (psia) psia->Release();
    for (UINT i = 0; i < n; i++) CoTaskMemFree(pidls[i]);
    CoTaskMemFree(pidls);
    CoUninitialize();
    return 0;
}
