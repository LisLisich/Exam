#include <windows.h>
#include <cstdio>
#include <cstring>
#include <string>

void center(HANDLE out, const std::string& line, int offset)
{
    CONSOLE_SCREEN_BUFFER_INFO info{};
    if (GetConsoleScreenBufferInfo(out,&info)) {
        auto r=info.srWindow;
        int width=r.Right-r.Left+1;
        SHORT x=SHORT(r.Left+max(0,(width-int(line.size()))/2));
        SHORT y=SHORT(min(int(r.Bottom),(r.Top+r.Bottom)/2+offset));
        SetConsoleCursorPosition(out,{x,y});
    }
    puts(line.c_str());
}

int main()
{
    char FName[80]{};
    printf("File name in current directory: ");
    if (!fgets(FName,sizeof FName,stdin)) return 1;
    size_t len=strcspn(FName,"\r\n");
    if (len==79 && FName[len]!='\n') {
        int ch=getchar();
        if (ch!='\n' && ch!=EOF) { puts("Name too long!"); return 1; }
    }
    FName[len]=0;
    WIN32_FILE_ATTRIBUTE_DATA data{};
    if (!len || strpbrk(FName,"\\/:*?") ||
        !GetFileAttributesExA(FName,GetFileExInfoStandard,&data) ||
        (data.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY)) {
        puts("File not found!");
        return 1;
    }
    ULARGE_INTEGER size{};
    size.HighPart=data.nFileSizeHigh;
    size.LowPart=data.nFileSizeLow;
    DWORD flags=data.dwFileAttributes;
    std::string attrs="Attributes:";
    if(flags&FILE_ATTRIBUTE_READONLY) attrs+=" read-only";
    if(flags&FILE_ATTRIBUTE_HIDDEN) attrs+=" hidden";
    if(flags&FILE_ATTRIBUTE_ARCHIVE) attrs+=" archive";
    if(flags&FILE_ATTRIBUTE_SYSTEM) attrs+=" system";
    if(flags&FILE_ATTRIBUTE_COMPRESSED) attrs+=" compressed";
    if(flags&FILE_ATTRIBUTE_NORMAL) attrs+=" normal";
    attrs+=" (mask "+std::to_string(flags)+")";
    HANDLE out=GetStdHandle(STD_OUTPUT_HANDLE);
    CONSOLE_SCREEN_BUFFER_INFO old{};
    BOOL console=GetConsoleScreenBufferInfo(out,&old);
    if(console) SetConsoleTextAttribute(out,FOREGROUND_GREEN|FOREGROUND_INTENSITY);
    center(out,"Size: "+std::to_string(size.QuadPart)+" bytes",0);
    center(out,attrs,1);
    if(console) SetConsoleTextAttribute(out,old.wAttributes);
}
