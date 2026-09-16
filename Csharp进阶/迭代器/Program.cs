using System.Collections;

namespace 迭代器
{
    public class Week: IEnumerable
    {
        private readonly string[] _days = { "周一", "周二", "周三", "周四", "周五", "周六", "周日" };

        public IEnumerator GetEnumerator() => new WeekEnumerator(_days);

        private class WeekEnumerator : IEnumerator
        {
            private readonly string[] _days;
            private int _index = -1;

            public WeekEnumerator(string[] days) => _days = days;

            public object Current => _days[_index];

            public bool MoveNext()
            {
                _index++;                     // 先往后移
                return _index < _days.Length; // 是否在范围内
            }

            public void Reset() => _index = -1;
        }

    }

    public class Week2 : IEnumerable
    {
        private readonly string[] _days =
            { "周一", "周二", "周三", "周四", "周五", "周六", "周日" };

        public IEnumerator GetEnumerator()
        {
            foreach (var day in _days)
                yield return day;      // 吐出一个元素，然后"暂停"在这
        }
    }
    public class NumberBag : IEnumerable<int>
    {
        public IEnumerator<int> GetEnumerator()
        {
            yield return 10;
            yield return 20;
            yield return 30;
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public static class Utils
    {
        public static IEnumerable<int> Evens(int max)
        {
            for (int i = 0; i <= max; i += 2)
            {
                Console.WriteLine($"  (正在产生 {i})");
                yield return i;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 1. 手写迭代器 ===");
            foreach (var d in new Week()) 
            {
                Console.Write(d + " ");
            } 
            Console.WriteLine("\n");

            Console.WriteLine("=== 2. yield return 版 ===");
            foreach (var d in new Week2()) Console.Write(d + " ");
            Console.WriteLine("\n");

            Console.WriteLine("=== 3. 泛型版 ===");
            foreach (int n in new NumberBag()) Console.Write(n + " ");

            Console.WriteLine("\n");

            Console.WriteLine("=== 4. 惰性求值（注意打印顺序）===");
            Console.WriteLine("开始 foreach:");
            foreach (int n in Utils.Evens(10))
            {
                Console.WriteLine($"  取到 {n}");
                if (n == 4) { Console.WriteLine("  提前 break"); break; }
            }

            Console.WriteLine("\n=== 手动使用迭代器 ===");
            IEnumerator<int> e = Utils.Evens(4).GetEnumerator();
            while (e.MoveNext())
                Console.WriteLine($"  MoveNext -> {e.Current}");
        }

    }
}
