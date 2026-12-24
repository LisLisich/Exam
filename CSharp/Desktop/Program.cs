using PM01;
using System.Text.Json;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        using var form = new PracticeForm();
        if (args.Length == 2 && args[0] == "--check")
        {
            form.ShowInTaskbar = false;
            form.Opacity = 0;
            form.Show();
            form.Check(args[1]);
            return;
        }
        Application.Run(form);
    }
}

public class PracticeForm : Form
{
    readonly ComboBox task = new() { DropDownStyle=ComboBoxStyle.DropDownList };
    readonly Label help = new();
    readonly TextBox input = new() { Multiline=true, ScrollBars=ScrollBars.Vertical };
    readonly TextBox output = new() { Multiline=true, ReadOnly=true, ScrollBars=ScrollBars.Both, WordWrap=false };
    readonly Button open = new() { Text="Открыть TXT" };
    readonly Button run = new() { Text="Вычислить" };
    readonly TextBox x = new(), eps = new();
    readonly int[] ids = [13,14,15,16,17,18,19,20,21,25,26,27,28,29,30,31,32,33,34];
    int Id => ids[task.SelectedIndex];
    bool Series => Id is >=29 and <=32;
    public PracticeForm()
    {
        Text = "ПМ.01   /   Практикум";
        Font = new Font("Segoe UI", 11);
        ClientSize = new Size(800,565);
        MinimumSize = new Size(825,615);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        void Add(Control c,int left,int top,int width,int height)
        {
            c.SetBounds(left,top,width,height);
            Controls.Add(c);
        }
        Add(task,24,24,510,36);
        Add(open,550,22,222,36);
        Add(help,24,77,745,35);
        Add(input,24,118,748,130);
        Add(x,24,118,345,40);
        Add(eps,395,118,377,40);
        x.PlaceholderText="Аргумент x";
        eps.PlaceholderText="Точность ε";
        Add(run,24,265,215,44);
        run.BackColor=Color.FromArgb(17,91,83);
        run.ForeColor=Color.White;
        var clear = new Button {Text="Очистить"};
        Add(clear,250,265,150,44);
        var game = new Button {Text="Угадай число"};
        Add(game,550,265,222,44);
        Add(output,24,330,748,210);
        output.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top|AnchorStyles.Bottom;
        output.BackColor=Color.FromArgb(242,247,247);
        output.Font=new Font("Consolas",11);
        task.Items.AddRange(new string[] {
            "13   Цилиндр","14   Конус","15   Прямоугольный параллелепипед","16   Куб",
            "17   Разворот и уникальные символы","18   Пробелы и слова","19   Регистр букв","20   Цифры",
            "21   Площадь треугольника","25   Кусочная функция","26   Модуль","27   Корень или модуль",
            "28   Обратное число","29   Логарифм","30   Экспонента","31   Синус","32   Косинус",
            "33   Рассылка текста","34   Счётчик событий"});
        foreach (var field in new[]{x,eps})
        {
            field.KeyPress += (_,e) => {
                if (char.IsControl(e.KeyChar)) return;
                e.Handled=true;
                string t=field.Text.Remove(field.SelectionStart,field.SelectionLength);
                if (char.IsAsciiDigit(e.KeyChar)) field.SelectedText=e.KeyChar.ToString();
                if (e.KeyChar is '.' or ',' && !t.Contains(',')) field.SelectedText=",";
            };
            field.TextChanged += (_,_) => {
                output.Clear();
                if (Series) run.Enabled=x.TextLength>0 && eps.TextLength>0;
            };
        }
        input.TextChanged += (_,_) => output.Clear();
        clear.Click += (_,_) => {input.Clear();x.Clear();eps.Clear();output.Clear();};
        task.SelectedIndexChanged += (_,_) => {
            open.Visible=Id<=16;
            input.Visible=!Series && Id<33;
            x.Visible=eps.Visible=Series;
            run.Text=Id>=33 ? "Открыть формы" : "Вычислить";
            help.Text=Id switch {
                13 or 14 => "Радиус и высота через пробел. Каждая строка задаёт одно тело.",
                15 => "Длина, ширина и высота через пробел. Одно тело на строку.",
                16 => "Длина ребра. Одно число на строку.",
                <=20 => "Введите строку и нажмите «Вычислить».",
                21 => "Три стороны через пробел.",
                <=28 => "Введите число от −10 до 10.",
                29 => "Слева x от 1 до 2, справа ε строго между 0 и 1.",
                <=32 => "Слева x от 0 до 1, справа ε строго между 0 и 1. Углы в радианах.",
                _ => "Источник вызовет методы двух наблюдателей через один делегат."
            };
            input.Text=Id switch {13 or 14=>"2 3",15=>"2 3 4",16=>"2",<=20=>"абракадабра 123",21=>"3 4 5",_=>"5"};
            x.Text=Id==29 ? "1,7" : "0,5";
            eps.Text="0,001";
            output.Clear();
            run.Enabled=true;
        };
        game.Click+=(_,_)=>new Game().Show(this);
        open.Click+=(_,_)=>{
            using var dialog = new OpenFileDialog { Filter="Текстовые файлы|*.txt|Все файлы|*.*" };
            if (dialog.ShowDialog()!=DialogResult.OK) return;
            try { input.Text=File.ReadAllText(dialog.FileName); Calculate(); }
            catch(Exception e) { output.Text=e.Message; }
        };
        run.Click+=(_,_)=>Calculate();
        task.SelectedIndex=0;
    }

    void Calculate()
    {
        output.Clear();
        try
        {
            string s=input.Text;
            if (Id<=16)
            {
                if (string.IsNullOrWhiteSpace(s)) throw new FormatException("Нет данных");
                var lines=new List<string>();
                int i=0;
                foreach(string row in input.Lines)
                {
                    i++;
                    if (row.Length==0 && i==input.Lines.Length) continue;
                    try { lines.Add($"{i}. {Tasks.Solid(Id,row)}"); }
                    catch(Exception e) { lines.Add($"{i}. Ошибка: {e.Message}"); }
                }
                output.Lines=lines.ToArray();
            }
            else if (Id<=20)
            {
                output.Lines=Id switch {
                    17=>[Strings.Reverse(s),Strings.Unique(s)],
                    18=>[Strings.NoSpaces(s),$"Слов: {Strings.Words(s)}"],
                    19=>[Strings.Upper(s), Strings.Lower(s)],
                    _=>[$"Цифр: {Strings.Digits(s)}",Strings.NoDigits(s)] };
            }
            else if (Id==21)
            {
                var a=s.Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(Tasks.Number).ToArray();
                if(a.Length!=3) throw new FormatException("Нужно три стороны");
                output.Text=$"S = {Tasks.Triangle(a[0],a[1],a[2]):F2}";
            }
            else if(Id<=28) output.Text=$"F(x) = {Tasks.F(Id,Tasks.Number(s)):G12}";
            else if(Series)
            {
                var a=Tasks.Series(Id,Tasks.Number(x.Text),Tasks.Number(eps.Text));
                output.Text=FormattableString.Invariant($"S={a.sum:F8}  f={a.reference:F8}  N={a.count}");
            }
            else new Form1(Id==34).Show(this);
        }
        catch(Exception e) {output.Text=e.Message;}
    }

    public void Check(string path)
    {
        var rows=new Dictionary<int,List<string>>();
        foreach (int id in new[]{29,30,31,32})
        {
            task.SelectedIndex=Array.IndexOf(ids,id);
            string a=x.Text;
            var results = rows[id] = new();
            x.Text="";
            foreach(char c in "1a.2,-") {
                var key = new KeyPressEventArgs(c);
                typeof(Control).GetMethod("OnKeyPress",System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance).Invoke(x,[key]);
            }
            results.Add(x.Text);
            x.Clear();
            results.Add(run.Enabled ? "Активна" : "Заблокирована");
            foreach(var pair in new[]{(a,"0,001"),(a,"0,000001"),(a,"1,5"),(id==29?"0,45":"1,2","0,01"),(id==29?"1":"0","0,01")})
            {
                x.Text=pair.Item1; eps.Text=pair.Item2; run.PerformClick(); results.Add(output.Text);
            }
        }
        foreach(int id in new[]{13,14,15,16,17,18,19,20,21,25,26,27,28})
        {
            task.SelectedIndex=Array.IndexOf(ids,id);
            run.PerformClick();
            rows[id]=[output.Text];
        }
        File.WriteAllText(path,JsonSerializer.Serialize(rows));
    }
}
