public delegate void Notify(object source);

public class Form1 : Form
{
    public string Message {get; private set;} = "";
    public int Count {get; private set;}
    Notify changed;
    public Form1(bool counter)
    {
        Text="Источник";
        ClientSize=new Size(310,130);
        var input=new TextBox {Left=20,Top=15,Width=270,Text="Привет",ReadOnly=counter};
        if(counter) input.Text="0";
        var send=new Button {Left=20,Top=60,Width=270,Height=40,Text=counter?"Прибавить 1":"Передать"};
        Controls.AddRange([input,send]);
        var first=new Form2();
        var second=new Form3();
        changed+=first.See;
        changed+=second.See;
        first.FormClosed+=(_,_)=>changed-=first.See;
        second.FormClosed+=(_,_)=>changed-=second.See;
        Shown+=(_,_)=>{
            first.Show(this); second.Show(this);
            first.Location=new Point(Left,Bottom);
            second.Location=new Point(Left,first.Bottom);
        };
        send.Click+=(_,_)=>{
            Count++;
            if(counter) input.Text=Count.ToString();
            Message=input.Text;
            changed?.Invoke(this);
        };
    }
}

public class Form2 : Form
{
    public Form2() {Text="Текущее значение"; Height=120; Width=320; Controls.Add(new TextBox {Dock=DockStyle.Fill,Multiline=true,ReadOnly=true});}
    public void See(object source) => Controls[0].Text=((Form1)source).Message;
}

public class Form3 : Form
{
    readonly ListBox log=new() {Dock=DockStyle.Fill};
    public Form3() {Text="Журнал"; Height=170; Width=320; Controls.Add(log);}
    public void See(object source)
    {
        var f=(Form1)source;
        log.Items.Insert(0,$"{f.Count}. {f.Message}");
    }
}
