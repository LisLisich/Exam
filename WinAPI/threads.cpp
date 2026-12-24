#include <windows.h>
#include <cstdio>

CRITICAL_SECTION lock;
int counter=0;
DWORD WINAPI Add(LPVOID)
{
    for(int i=0;i<10000;i++){
        EnterCriticalSection(&lock);
        ++counter;
        LeaveCriticalSection(&lock);
    }
    return 0;
}

int main()
{
    InitializeCriticalSection(&lock);
    HANDLE workers[2]{};
    int count=0;
    for(;count<2;count++) {
        workers[count]=CreateThread(nullptr,0,Add,nullptr,0,nullptr);
        if(!workers[count]) { printf("CreateThread: %lu\n",GetLastError()); break; }
    }
    if(count && WaitForMultipleObjects(count,workers,TRUE,INFINITE)==WAIT_FAILED) return 2;
    for(int i=0;i<count;i++) CloseHandle(workers[i]);
    DeleteCriticalSection(&lock);
    printf("%d\n",counter);
    return counter==20000 ? 0 : 1;
}
