using Microsoft.VisualStudio.TestTools.UnitTesting;
using PM01;

[TestClass]
public class PracticeTests
{
    [TestMethod]
    [DataRow(25,5.0,24.0)]
    [DataRow(25,-1.5,-0.832050294337844)]
    [DataRow(25,0.0,1.0)]
    [DataRow(25,-10.0,-0.995037190209989)]
    [DataRow(25,10.0,99.0)]
    [DataRow(25,0.001,-0.999999)]
    [DataRow(25,-0.001,-0.000999999500000375)]
    [DataRow(26,-3.0,3.0)]
    [DataRow(26,3.0,3.0)]
    [DataRow(26,0.0,0.0)]
    [DataRow(27,-4.0,4.0)]
    [DataRow(27,4.0,2.0)]
    [DataRow(27,0.0,0.0)]
    [DataRow(28,-2.0,-0.5)]
    [DataRow(28,0.0,0.0)]
    [DataRow(28,2.0,0.5)]
    [DataRow(26,-10.0,10.0)]
    [DataRow(26,10.0,10.0)]
    [DataRow(27,-10.0,10.0)]
    [DataRow(27,10.0,3.162277660168379)]
    [DataRow(28,-10.0,-0.1)]
    [DataRow(28,10.0,0.1)]
    public void Value(int id, double x, double expected) =>
        Assert.AreEqual(expected, Tasks.F(id,x), 1e-12);

    [TestMethod]
    [DataRow(25)][DataRow(26)][DataRow(27)][DataRow(28)]
    public void Outside(int id)
    {
        foreach(double x in new[]{-10.001,10.001,-25,124,double.NaN})
        {
            var e=Assert.ThrowsException<ArgumentException>(()=>Tasks.F(id,x));
            Assert.AreEqual("Функция не определена.",e.Message);
        }
    }

    [TestMethod]
    [DataRow(6.0,3.0,7.0,8.94427191)]
    [DataRow(3.2,6.0,4.8,7.6498366)]
    [DataRow(3.0,4.0,5.0,6.0)]
    public void Area(double a,double b,double c,double expected) =>
        Assert.AreEqual(expected,Tasks.Triangle(a,b,c),1e-7);

    [TestMethod]
    [DataRow(6,-3,0)][DataRow(3,4,12)][DataRow(3,12,4)][DataRow(12,3,4)]
    [DataRow(3,4,7)][DataRow(3,7,4)][DataRow(7,3,4)]
    public void InvalidTriangle(int a,int b,int c)
    {
        var e=Assert.ThrowsException<ArgumentException>(()=>Tasks.Triangle(a,b,c));
        Assert.AreEqual(b<=0?"Данные не корректны!":"Треугольник нельзя построить!",e.Message);
    }

    [TestMethod]
    public void Arrays()
    {
        Assert.AreEqual(3.0,Tasks.Mean([2,4,7],2));
        Assert.AreEqual(0.0,Tasks.Mean([1,3],2));
        Assert.AreEqual(-2147483648.0,Tasks.Mean([int.MinValue],-1));
        Assert.ThrowsException<ArgumentException>(()=>Tasks.Mean([],0));
        Assert.AreEqual(7L,Tasks.SumPositive([-1,0,3,4]));
        Assert.AreEqual(1,Tasks.FirstMin([2,-1,-1]));
        Assert.AreEqual(-1,Tasks.FirstMin([]));
        Assert.IsFalse(Tasks.Bounds([],out _,out _));
        Assert.IsTrue(Tasks.Bounds([2,-3,9],out int lo,out int hi));
        Assert.AreEqual((-3,9),(lo,hi));
    }

    [TestMethod]
    public void StringsAndFiles()
    {
        Assert.AreEqual("баа",Strings.Reverse("ааб"));
        Assert.AreEqual("аб",Strings.Unique("ааб"));
        Assert.AreEqual(2,Strings.Words("  а   б "));
        Assert.AreEqual("ТЕСТ",Strings.Upper("тест"));
        Assert.AreEqual("АБ",Strings.NoDigits("А1Б2"));
        StringAssert.Contains(Tasks.Solid(13,"2 3"),"V = 37.699112");
        StringAssert.Contains(Tasks.Solid(14,"2 3"),"V = 12.566371");
        StringAssert.Contains(Tasks.Solid(15,"2 3 4"),"V = 24");
        StringAssert.Contains(Tasks.Solid(16,"2"),"V = 8");
        Assert.ThrowsException<FormatException>(()=>Tasks.Solid(13,"1"));
        Assert.ThrowsException<ArgumentException>(()=>Tasks.Solid(13,"0 1"));
    }

    [TestMethod]
    [DataRow(29,1.7,0.530628251,15,32)]
    [DataRow(30,0.5,1.648721271,7,10)]
    [DataRow(31,0.5,0.479425539,4,6)]
    [DataRow(32,0.5,0.877582562,5,6)]
    public void Accuracy(int id,double x,double expected,int n1,int n2)
    {
        var coarse=Tasks.Series(id,x,0.001);
        var fine=Tasks.Series(id,x,0.000001);
        Assert.AreEqual(n1,coarse.count);
        Assert.AreEqual(n2,fine.count);
        Assert.AreEqual(expected,coarse.sum,0.001);
        Assert.AreEqual(expected,fine.sum,0.000001);
        Assert.ThrowsException<ArgumentException>(()=>Tasks.Series(id,x,1.5));
        Assert.ThrowsException<ArgumentException>(()=>Tasks.Series(id,-0.45,0.001));
    }
    [TestMethod]
    public void Limits()
    {
        Assert.AreEqual(Math.Exp(1),Tasks.Series(30,1,1e-6).sum,1e-6);
        Assert.AreEqual(Math.Log(2),Tasks.Series(29,2,0.001).sum,0.001);
        Assert.ThrowsException<ArgumentException>(()=>Tasks.Series(29,2.1,0.001));
        Assert.ThrowsException<ArithmeticException>(()=>Tasks.Series(29,2,1e-8));
    }
}
