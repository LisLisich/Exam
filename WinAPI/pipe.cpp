#include <windows.h>
#include <cstdio>
#include <string>

int copyBytes(HANDLE from, HANDLE to, bool pipe)
{
    char buf[4096];
    for(;;) {
        DWORD n=0;
        if(!ReadFile(from,buf,sizeof buf,&n,nullptr)) {
            if(pipe && GetLastError()==ERROR_BROKEN_PIPE) return 0;
            return 3;
        }
        if(!n) return 0;
        DWORD done=0;
        while(done<n) {
            DWORD written=0;
            if(!WriteFile(to,buf+done,n-done,&written,nullptr) || !written) return 4;
            done+=written;
        }
    }
}

HANDLE start(const std::wstring& exe, const std::wstring& args)
{
    STARTUPINFOW si{};
    si.cb=sizeof si;
    PROCESS_INFORMATION pi{};
    std::wstring cmd=L"\""+exe+L"\" "+args;
    if(!CreateProcessW(exe.c_str(),cmd.data(),nullptr,nullptr,TRUE,0,nullptr,nullptr,&si,&pi)) {
        fprintf(stderr,"CreateProcess: %lu\n",GetLastError());
        return nullptr;
    }
    CloseHandle(pi.hThread);
    return pi.hProcess;
}

DWORD finish(HANDLE child)
{
    if(!child) return 1;
    DWORD code=1;
    if(WaitForSingleObject(child,INFINITE)==WAIT_OBJECT_0) GetExitCodeProcess(child,&code);
    CloseHandle(child);
    return code;
}

int wmain(int argc, wchar_t** argv)
{
    // Запущенные копии получают только свой конец канала.
    if(argc==4 && !wcscmp(argv[1],L"send")) {
        HANDLE output=(HANDLE)(UINT_PTR)_wcstoui64(argv[2],nullptr,10);
        HANDLE file=CreateFileW(argv[3],GENERIC_READ,FILE_SHARE_READ,nullptr,OPEN_EXISTING,0,nullptr);
        if(file==INVALID_HANDLE_VALUE) {
            fprintf(stderr,"CreateFile: %lu\n",GetLastError());
            CloseHandle(output);
            return 2;
        }
        int code=copyBytes(file,output,false);
        CloseHandle(file);
        CloseHandle(output);
        return code;
    }
    if(argc==3 && !wcscmp(argv[1],L"receive")) {
        HANDLE input=(HANDLE)(UINT_PTR)_wcstoui64(argv[2],nullptr,10);
        int code=copyBytes(input,GetStdHandle(STD_OUTPUT_HANDLE),true);
        CloseHandle(input);
        return code;
    }
    if(argc!=2) {fprintf(stderr,"Usage: pipe.exe input.txt\n"); return 1;}
    wchar_t exe[32768]{};
    DWORD len=GetModuleFileNameW(nullptr,exe,32768);
    if(!len || len>=32768) return 1;
    HANDLE readEnd,writeEnd;
    if(!CreatePipe(&readEnd,&writeEnd,nullptr,0)) return 1;
    HANDLE receiver=nullptr,sender=nullptr;
    if(SetHandleInformation(readEnd,HANDLE_FLAG_INHERIT,HANDLE_FLAG_INHERIT))
        receiver=start(exe,L"receive "+std::to_wstring((UINT_PTR)readEnd));
    CloseHandle(readEnd);
    if(receiver && SetHandleInformation(writeEnd,HANDLE_FLAG_INHERIT,HANDLE_FLAG_INHERIT))
        sender=start(exe,L"send "+std::to_wstring((UINT_PTR)writeEnd)+L" \""+argv[1]+L"\"");
    // Без этого закрытия получатель будет бесконечно ждать продолжения.
    CloseHandle(writeEnd);
    DWORD a=finish(sender);
    DWORD b=finish(receiver);
    return int(a ? a : b);
}
