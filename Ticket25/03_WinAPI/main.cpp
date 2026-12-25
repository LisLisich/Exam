#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <cstdio>
#include <cstring>
#include <string>

constexpr int N = 3;
constexpr int ROUNDS = 3;
constexpr wchar_t LOG[] = L"philosophers.txt";
constexpr wchar_t FILE_LOCK[] = L"Local\\PM01_25_File";
const wchar_t* const FORKS[N] = {
    L"Local\\PM01_25_Fork0", L"Local\\PM01_25_Fork1", L"Local\\PM01_25_Fork2"
};

int failure(const char* operation, DWORD code = GetLastError()) {
    std::fprintf(stderr, "%s: error %lu\n", operation, (unsigned long)code);
    return 1;
}

// Один и тот же протокол применяется при очистке, дополнении и итоговом чтении.
// Каждый писатель сначала читает журнал, затем дописывает одну строку.
bool accessLog(HANDLE mutex, int id, int round, bool reset = false) {
    DWORD state = WaitForSingleObject(mutex, INFINITE);
    if (state == WAIT_ABANDONED) {
        ReleaseMutex(mutex);
        failure("Abandoned file mutex", state);
        return false;
    }
    if (state != WAIT_OBJECT_0) {
        failure("WaitForSingleObject");
        return false;
    }

    // Нулевой режим совместного доступа запрещает второе открытие файла.
    HANDLE file = CreateFileW(LOG, GENERIC_READ | GENERIC_WRITE, 0, nullptr,
        reset ? CREATE_ALWAYS : OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, nullptr);
    bool ok = file != INVALID_HANDLE_VALUE;
    if (!ok) failure("CreateFileW");

    if (ok && !reset) {
        char data[4096] = {};
        DWORD bytes = 0;
        ok = ReadFile(file, data, sizeof(data) - 1, &bytes, nullptr) != FALSE;
        if (!ok) failure("ReadFile");
        if (ok && bytes == sizeof(data) - 1) {
            std::fprintf(stderr, "Unexpected log size\n");
            ok = false;
        }
        if (ok && id >= 0) {
            int number = 1;
            for (DWORD i = 0; i < bytes; ++i)
                if (data[i] == '\n') ++number;
            char line[128];
            int len = std::snprintf(line, sizeof(line),
                "%d. Philosopher %d, round %d, PID %lu\r\n",
                number, id + 1, round, (unsigned long)GetCurrentProcessId());
            DWORD written = 0;
            // После чтения всего журнала указатель находится в конце файла.
            ok = len > 0 && len < (int)sizeof(line) &&
                 WriteFile(file, line, (DWORD)len, &written, nullptr) && written == (DWORD)len;
            if (!ok) failure("WriteFile");
        } else if (ok) {
            std::printf("%s", data);
            int counts[N] = {};
            unsigned long pids[N] = {};
            int total = 0;
            const char* row = data;
            while (*row) {
                int seq, who, turn;
                const char* end = std::strstr(row, "\r\n");
                unsigned long pid;
                if (!end || std::sscanf(row, "%d. Philosopher %d, round %d, PID %lu",
                        &seq, &who, &turn, &pid) != 4 ||
                    seq != total + 1 || who < 1 || who > N || pid == 0) {
                    ok = false;
                    break;
                }
                int j = who - 1;
                if (turn != counts[j] + 1 || (pids[j] && pids[j] != pid)) {
                    ok = false;
                    break;
                }
                pids[j] = pid;
                ++counts[j];
                ++total;
                row = end + 2;
            }
            for (int i = 0; i < N; ++i) {
                if (counts[i] != ROUNDS) ok = false;
                for (int j = 0; j < i; ++j)
                    if (pids[i] == pids[j]) ok = false;
            }
            std::printf("Records: %d. Check: %s\n", total, ok ? "OK" : "FAILED");
        }
    }
    if (file != INVALID_HANDLE_VALUE && !CloseHandle(file)) ok = false;
    if (!ReleaseMutex(mutex)) ok = false;
    return ok;
}

// В каждом дочернем процессе работает один поток-философ.
DWORD WINAPI philosopher(LPVOID parameter) {
    int id = *static_cast<int*>(parameter);
    int left = id, right = (id + 1) % N;
    HANDLE pair[2] = { CreateMutexW(nullptr, FALSE, FORKS[left]),
                       CreateMutexW(nullptr, FALSE, FORKS[right]) };
    HANDLE fileMutex = CreateMutexW(nullptr, FALSE, FILE_LOCK);
    bool ok = pair[0] && pair[1] && fileMutex;
    if (!ok) failure("CreateMutexW");
    for (int r = 1; ok && r <= ROUNDS; ++r) {
        Sleep(25 + 10 * id);  // Размышление.
        // TRUE: захватить сразу обе вилки. Никто не ждёт вторую, удерживая первую.
        DWORD state = WaitForMultipleObjects(2, pair, TRUE, INFINITE);
        if (state == WAIT_OBJECT_0) {
            Sleep(40);  // Приём пищи.
            ok = accessLog(fileMutex, id, r);
        } else {
            failure("Wait for forks", state == WAIT_FAILED ? GetLastError() : state);
            ok = false;
            if (state < WAIT_ABANDONED_0 || state >= WAIT_ABANDONED_0 + 2) break;
        }
        if (!ReleaseMutex(pair[1])) ok = false;
        if (!ReleaseMutex(pair[0])) ok = false;
    }
    for (HANDLE h : pair) if (h) CloseHandle(h);
    if (fileMutex) CloseHandle(fileMutex);
    return ok ? 0 : 1;
}

int runChild(int id) {
    HANDLE thread = CreateThread(nullptr, 0, philosopher, &id, 0, nullptr);
    if (!thread) return failure("CreateThread");
    DWORD result = 1;
    if (WaitForSingleObject(thread, INFINITE) != WAIT_OBJECT_0 ||
        !GetExitCodeThread(thread, &result)) failure("Wait for worker");
    CloseHandle(thread);
    return (int)result;
}

int main(int argc, char** argv) {
    if (argc == 2 && argv[1][0] >= '0' && argv[1][0] <= '2' && !argv[1][1])
        return runChild(argv[1][0] - '0');
    if (argc != 1) return 1;

    // Родитель создаёт пустой журнал и запускает три копии этой программы.
    HANDLE guard = CreateMutexW(nullptr, FALSE, L"Local\\PM01_25_Controller");
    if (!guard) return failure("CreateMutexW");
    if (GetLastError() == ERROR_ALREADY_EXISTS) {
        CloseHandle(guard);
        return failure("Already running", ERROR_ALREADY_EXISTS);
    }
    HANDLE fileMutex = CreateMutexW(nullptr, FALSE, FILE_LOCK);
    bool ok = fileMutex && accessLog(fileMutex, -1, 0, true);
    wchar_t exe[32768];
    DWORD length = GetModuleFileNameW(nullptr, exe, 32768);
    if (!length || length >= 32768) {
        failure("GetModuleFileNameW");
        ok = false;
    }
    HANDLE children[N] = {};
    int started = 0;
    for (int i = 0; ok && i < N; ++i) {
        std::wstring cmd = L"\"" + std::wstring(exe) + L"\" " + std::to_wstring(i);
        STARTUPINFOW si = {};
        si.cb = sizeof(si);
        PROCESS_INFORMATION pi = {};
        if (!CreateProcessW(exe, cmd.data(), nullptr, nullptr, FALSE, 0,
                            nullptr, nullptr, &si, &pi)) {
            failure("CreateProcessW");
            ok = false;
            break;
        }
        children[started++] = pi.hProcess;
        CloseHandle(pi.hThread);
    }
    for (int i = 0; i < started; ++i) {
        DWORD code = 1;
        if (WaitForSingleObject(children[i], INFINITE) != WAIT_OBJECT_0 ||
            !GetExitCodeProcess(children[i], &code) || code != 0) ok = false;
        CloseHandle(children[i]);
    }
    if (ok) ok = accessLog(fileMutex, -1, 0);
    if (fileMutex) CloseHandle(fileMutex);
    CloseHandle(guard);
    return ok ? 0 : 1;
}
