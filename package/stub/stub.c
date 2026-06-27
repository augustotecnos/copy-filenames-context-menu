/*
 * Executavel stub minimo. Existe apenas para satisfazer o requisito do MSIX
 * de um <Application Executable="...">. Nunca e iniciado: a funcionalidade
 * real vive na extensao COM (CopyNames.dll), carregada via surrogate.
 */
#include <windows.h>

int WINAPI wWinMain(HINSTANCE hInstance, HINSTANCE hPrevInstance,
                    PWSTR pCmdLine, int nCmdShow)
{
    (void)hInstance; (void)hPrevInstance; (void)pCmdLine; (void)nCmdShow;
    return 0;
}
