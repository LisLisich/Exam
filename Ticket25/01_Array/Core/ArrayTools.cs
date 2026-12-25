using System;

namespace Ticket25
{
    public static class ArrayTools
    {
        /// <summary>Вставляет значение в новый массив, сохраняя исходный массив.</summary>
        /// <param name="a">Одномерный массив целых чисел.</param>
        /// <param name="k">Индекс вставки от 0 до длины включительно.</param>
        /// <param name="x">Вставляемое число.</param>
        /// <returns>Массив длины a.Length + 1.</returns>
        /// <exception cref="ArgumentNullException">Массив отсутствует.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Индекс вне границ.</exception>
        public static int[] Insert(int[] a, int k, int x)
        {
            if (a == null)
                throw new ArgumentNullException("a");
            int n = a.Length;
            if (k < 0 || k > n)
                throw new ArgumentOutOfRangeException("k");

            int[] b = new int[n + 1];
            for (int i = 0; i < k; i++)
                b[i] = a[i];

            b[k] = x;
            for (int i = k; i < n; i++)
                b[i + 1] = a[i];

            return b;
        }
    }
}
