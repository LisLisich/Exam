#include <windows.h>
#include <cstdio>
#include <cwchar>

const wchar_t* forks[3] = {L"PM25_Fork0", L"PM25_Fork1", L"PM25_Fork2"};

// Третий параметр CreateFileW равен 0. Пока файл открыт, другие его не откроют.
HANDLE openFile(DWORD access, DWORD mode)
{
    return CreateFileW(L"philosophers.txt", access, 0, nullptr, mode,
                       FILE_ATTRIBUTE_NORMAL, nullptr);
}

// Добавляем одну строку в конец файла.
bool writeLine(int id, int round)
{
    HANDLE file = openFile(FILE_APPEND_DATA, OPEN_EXISTING);
    if (file == INVALID_HANDLE_VALUE) return false;

    char line[100];
    int length = snprintf(line, sizeof(line), "Philosopher %d, round %d, PID %lu\r\n",
                          id + 1, round, (unsigned long)GetCurrentProcessId());
    DWORD written = 0;
    bool ok = WriteFile(file, line, (DWORD)length, &written, nullptr);
    CloseHandle(file);
    return ok && written == (DWORD)length;
}

// Каждый философ берёт две соседние вилки и ест три раза.
DWORD WINAPI philosopher(void* data)
{
    int id = *(int*)data;
    HANDLE pair[2];
    pair[0] = CreateMutexW(nullptr, FALSE, forks[id]);
    pair[1] = CreateMutexW(nullptr, FALSE, forks[(id + 1) % 3]);

    bool ok = pair[0] && pair[1];
    // У любой пары из трёх философов есть общая вилка.
    for (int round = 1; round <= 3 && ok; round++)
    {
        Sleep(100);  // Философ думает.
        // TRUE означает, что нужны сразу обе вилки.
        DWORD state = WaitForMultipleObjects(2, pair, TRUE, INFINITE);
        if (state == WAIT_FAILED) {
            ok = false;
            break;
        }

        Sleep(50);   // Философ ест.
        ok = writeLine(id, round);
        ReleaseMutex(pair[0]);
        ReleaseMutex(pair[1]);
    }

    if (pair[0]) CloseHandle(pair[0]);
    if (pair[1]) CloseHandle(pair[1]);
    if (!ok) return 1;
    return 0;
}

// Дочерний процесс запускает один поток и ждёт его завершения.
int runChild(int id)
{
    HANDLE thread = CreateThread(nullptr, 0, philosopher, &id, 0, nullptr);
    if (!thread) return 1;

    DWORD result = 1;
    WaitForSingleObject(thread, INFINITE);
    GetExitCodeThread(thread, &result);
    CloseHandle(thread);
    return result;
}

int runParent()
{
    // 1. Создаём пустой файл перед запуском философов.
    HANDLE file = openFile(GENERIC_WRITE, CREATE_ALWAYS);
    if (file == INVALID_HANDLE_VALUE) return 1;
    CloseHandle(file);

    // 2. Запускаем три копии этой программы.
    wchar_t exe[1024];
    DWORD size = GetModuleFileNameW(nullptr, exe, 1024);
    if (size == 0 || size >= 1024) return 1;
    HANDLE children[3];
    int started = 0;
    for (int i = 0; i < 3; i++)
    {
        wchar_t command[20];
        swprintf(command, 20, L"child %d", i);
        STARTUPINFOW info = {};
        info.cb = sizeof(info);
        PROCESS_INFORMATION process = {};
        if (!CreateProcessW(exe, command, nullptr, nullptr, FALSE, 0,
                            nullptr, nullptr, &info, &process)) break;
        children[i] = process.hProcess;
        started++;
        CloseHandle(process.hThread);
    }

    // 3. Ждём всех запущенных философов.
    bool ok = (started == 3);
    for (int i = 0; i < started; i++)
    {
        DWORD result = 1;
        WaitForSingleObject(children[i], INFINITE);
        GetExitCodeProcess(children[i], &result);
        CloseHandle(children[i]);
        if (result != 0) ok = false;
    }
    if (!ok) return 1;

    // 4. Все закончили запись. Теперь читаем и выводим девять строк.
    file = openFile(GENERIC_READ, OPEN_EXISTING);
    if (file == INVALID_HANDLE_VALUE) return 1;
    char text[1024] = {};
    DWORD bytes = 0;
    ok = ReadFile(file, text, sizeof(text) - 1, &bytes, nullptr);
    CloseHandle(file);
    if (!ok) return 1;
    printf("%s", text);
    return 0;
}

int main(int argc, char* argv[])
{
    // Родитель передаёт дочернему процессу номер 0, 1 или 2.
    if (argc == 2) {
        int id = argv[1][0] - '0';
        if (id < 0 || id > 2 || argv[1][1] != '\0') return 1;
        return runChild(id);
    }

    if (argc != 1) return 1;
    // Вторая копия родителя не должна очистить файл во время записи.
    HANDLE guard = CreateMutexW(nullptr, FALSE, L"PM25_Parent");
    if (!guard) return 1;
    if (GetLastError() == ERROR_ALREADY_EXISTS) {
        CloseHandle(guard);
        puts("Already running");
        return 1;
    }
    int result = runParent();
    CloseHandle(guard);
    if (result != 0) puts("Process or file error");
    return result;
}
