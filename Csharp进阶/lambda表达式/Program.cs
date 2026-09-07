namespace lambda表达式
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("lambda表达式");
            // 1. 无参无返回（你原来的）
            Action a = delegate () { Console.WriteLine("匿名函数逻辑"); };
            // 改成 Lambda
            Action a_lambda = () => { Console.WriteLine("匿名函数逻辑"); };

            // 2. 有参（你原来的）
            Action<int, string> b = delegate (int i, string str) { Console.WriteLine(i); Console.WriteLine(str); };
            // 改成 Lambda（参数类型可以省略，因为 Action 已经指明了）
            Action<int, string> b_lambda = (i, str) => { Console.WriteLine(i); Console.WriteLine(str); };

            // 3. 有返回值（你原来的）
            Func<int, int, int> c = delegate (int x, int y) { return x + y; };
            //改成 Lambda（这是最爽的，单行表达式直接写）
            Func<int, int, int> c_lambda = (x, y) => x + y; // 没有 return 关键字，没有分号，没有大括号

            Test t = new Test();

            // 原来你的写法
            t.Dosomething(100, delegate () { Console.WriteLine("随参数传入的匿名函数"); });

            // Lambda 写法（一行直接搞定）
            t.Dosomething(100, () => Console.WriteLine("随参数传入的Lambda"));

            Action ac2 = () => Console.WriteLine("1");
            ac2 += () => Console.WriteLine("2");
            // 下面这行移除是无效的！因为 () => Console.WriteLine("1") 重新创建了一个新对象
            ac2 -= () => Console.WriteLine("1");
            // ac2 执行时依然会输出 "1" 和 "2"
        }
    }

    class Test
    {
        public Action action;

        public void Dosomething(int a, Action fun)
        {
            Console.WriteLine(a);
            fun();
        }

        public Action GetFun()
        {
            return delegate ()
            {
                Console.WriteLine("返回的匿名函数");
            };
        }
    }
}
