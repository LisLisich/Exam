public class Game : Form
{
    readonly Random random = new();
    readonly System.Windows.Forms.Timer clock = new() { Interval=250 };
    int target;
    long deadline;
    public Game()
    {
        Text="Угадай число";
        ClientSize=new Size(520,305);
        var hint=new Label{Left=25, Top=25, Width=470, Height=50};
        var remaining=new Label{Left=25, Top=140, Width=470, Height=50};
        var input=new TextBox {Left=25,Top=85,Width=180};
        var guess=new Button{Left=230,Top=80,Width=220,Height=36,Text="Проверить"};
        var restart=new Button{Left=25,Top=210,Width=180,Height=40,Text="Новый раунд"};
        var config=new Button{Left=230,Top=210,Width=220,Height=40,Text="Настройки"};
        Controls.AddRange([hint,remaining,input,guess,restart,config]);
        AcceptButton=guess;
        void StartRound()
        {
            target=random.Next(1,101);
            deadline=Environment.TickCount64+120000;
            remaining.Text="Осталось 120 с";
            hint.Text="Введите число от 1 до 100";
            guess.Enabled=true;
            input.Clear();
            clock.Start();
        }
        bool Expired()
        {
            long left=deadline-Environment.TickCount64;
            remaining.Text=$"Осталось {Math.Max(0,(left+999)/1000)} с";
            if(left>0) return false;
            hint.Text=$"Время вышло. Ответ {target}";
            guess.Enabled=false;
            clock.Stop();
            return true;
        }
        clock.Tick+=(_,_)=>Expired();
        FormClosed+=(_,_)=>clock.Dispose();
        guess.Click+=(_,_)=>{
            if(Expired()) return;
            if (!int.TryParse(input.Text,out int n) || n<1 || n>100) hint.Text="Нужно целое от 1 до 100";
            else if(n<target) hint.Text="Загаданное число больше";
            else if(n>target) hint.Text="Загаданное число меньше";
            else {hint.Text="Угадал!"; guess.Enabled=false; clock.Stop();}
        };
        restart.Click+=(_,_)=>StartRound();
        config.Click+=(_,_)=>{
            using var dlg=new Form {Text="Настройки", ClientSize=new Size(350,265),StartPosition=FormStartPosition.CenterParent};
            NumericUpDown Field(int y,string label,int min,int max,int value)
            {
                var num=new NumericUpDown{Left=190,Top=y,Minimum=min,Maximum=max,Value=Math.Clamp(value,min,max)};
                dlg.Controls.AddRange([new Label{Text=label,Top=y,Left=15,Width=165},num]);
                return num;
            }
            var w=Field(20,"Ширина",520,1200,ClientSize.Width);
            var h=Field(65,"Высота",305,800,ClientSize.Height);
            var size=Field(110,"Размер подписей",9,18,(int)hint.Font.Size);
            var color=new Button{Text="Цвет фона",Left=15,Top=165,Width=150,Height=45,BackColor=BackColor};
            color.Click+=(_,_)=>{using var pick=new ColorDialog(); if(pick.ShowDialog()==DialogResult.OK) color.BackColor=pick.Color;};
            dlg.Controls.AddRange([color,new Button {Text="Применить",Left=190,Top=165,Width=140,Height=45,DialogResult=DialogResult.OK}]);
            if(dlg.ShowDialog(this)!=DialogResult.OK) return;
            ClientSize=new Size((int)w.Value,(int)h.Value);
            BackColor=color.BackColor;
            hint.ForeColor=remaining.ForeColor=BackColor.GetBrightness()<0.5?Color.White:Color.Black;
            hint.Font=remaining.Font=new Font("Segoe UI",(float)size.Value);
        };
        StartRound();
    }
}
