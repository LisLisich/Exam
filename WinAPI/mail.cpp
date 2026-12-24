#include <windows.h>
#include <cstdio>
#include <string>

int main()
{
    // Локальное имя с PID исключает коллизию параллельных запусков.
    auto name=L"\\\\.\\mailslot\\study_"+std::to_wstring(GetCurrentProcessId());
    HANDLE box=CreateMailslotW(name.c_str(),256,1500,nullptr);
    if(box==INVALID_HANDLE_VALUE) {printf("CreateMailslot: %lu\n",GetLastError()); return 1;}
    HANDLE sender=CreateFileW(name.c_str(),GENERIC_WRITE,FILE_SHARE_READ,nullptr,OPEN_EXISTING,0,nullptr);
    if(sender==INVALID_HANDLE_VALUE) {printf("CreateFile: %lu\n",GetLastError()); CloseHandle(box); return 2;}
    const char message[]="Local message";
    char buf[256]{};
    DWORD n=0;
    bool ok=WriteFile(sender,message,sizeof message,&n,nullptr) && n==sizeof message &&
        ReadFile(box,buf,sizeof buf,&n,nullptr) && n==sizeof message && !memcmp(buf,message,n);
    if(ok) puts(buf);
    else printf("Transfer failed: %lu\n",GetLastError());
    CloseHandle(sender);
    CloseHandle(box);
    return ok ? 0 : 3;
}
