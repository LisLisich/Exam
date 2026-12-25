using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ticket25;

namespace Ticket25Tests
{
    [TestClass]
    public class InsertTests
    {
        private static void Check(int[] a, int k, int x, int[] expected)
        {
            int[] before = (int[])a.Clone();
            int[] actual = ArrayTools.Insert(a, k, x);
            CollectionAssert.AreEqual(expected, actual);
            CollectionAssert.AreEqual(before, a);
            Assert.AreNotSame(a, actual);
        }

        // Вставка в начало
        [TestMethod]
        public void TC01()
        {
            Check(new int[] { 2, 4, 6 }, 0, 9, new int[] { 9, 2, 4, 6 });
        }

        // Внутренняя позиция
        [TestMethod]
        public void TC02()
        {
            Check(new int[] { 2, 4, 6 }, 1, 9, new int[] { 2, 9, 4, 6 });
        }

        // Перед последним
        [TestMethod]
        public void TC03()
        {
            Check(new int[] { 2, 4, 6 }, 2, 9, new int[] { 2, 4, 9, 6 });
        }

        // После последнего
        [TestMethod]
        public void TC04()
        {
            Check(new int[] { 2, 4, 6 }, 3, 9, new int[] { 2, 4, 6, 9 });
        }

        // Пустой массив
        [TestMethod]
        public void TC05()
        {
            Check(new int[] {  }, 0, 7, new int[] { 7 });
        }

        // Один элемент, слева
        [TestMethod]
        public void TC06()
        {
            Check(new int[] { 5 }, 0, -1, new int[] { -1, 5 });
        }

        // Один элемент, справа
        [TestMethod]
        public void TC07()
        {
            Check(new int[] { 5 }, 1, 0, new int[] { 5, 0 });
        }

        // Повтор значения
        [TestMethod]
        public void TC08()
        {
            Check(new int[] { 1, 2, 2 }, 1, 2, new int[] { 1, 2, 2, 2 });
        }

        // Ноль и разные знаки
        [TestMethod]
        public void TC09()
        {
            Check(new int[] { -3, 5 }, 1, 0, new int[] { -3, 0, 5 });
        }

        // Минимум Int32
        [TestMethod]
        public void TC10()
        {
            Check(new int[] { 1 }, 0, -2147483648, new int[] { -2147483648, 1 });
        }

        // Максимум Int32
        [TestMethod]
        public void TC11()
        {
            Check(new int[] { 1 }, 1, 2147483647, new int[] { 1, 2147483647 });
        }

        // Индекс −1
        [TestMethod]
        public void TC12()
        {
            var error = Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => ArrayTools.Insert(new int[] { 2, 4, 6 }, -1, 9));
            Assert.AreEqual("k", error.ParamName);
        }

        // Индекс n + 1
        [TestMethod]
        public void TC13()
        {
            var error = Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => ArrayTools.Insert(new int[] { 2, 4, 6 }, 4, 9));
            Assert.AreEqual("k", error.ParamName);
        }

        // Пустой, индекс 1
        [TestMethod]
        public void TC14()
        {
            var error = Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => ArrayTools.Insert(new int[] {  }, 1, 7));
            Assert.AreEqual("k", error.ParamName);
        }

        // Нет массива
        [TestMethod]
        public void TC15()
        {
            var error = Assert.ThrowsException<ArgumentNullException>(
                () => ArrayTools.Insert(null, 0, 5));
            Assert.AreEqual("a", error.ParamName);
        }
    }
}
