namespace 匿名函数
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("匿名函数");

            //1.无参无返回
            Action a = delegate ()
            {
                Console.WriteLine("匿名函数逻辑");

            };

            a();

            //2.有参
            Action<int, string> b = delegate (int i, string str)
            {
                Console.WriteLine(i);
                Console.WriteLine(str);
            };
            b(10, "Hello, World!");

            //3.有返回值
            Func<int, int, int> c = delegate (int x, int y)
            {
                return x + y;
            };
            int result = c(5, 10);
            Console.WriteLine(result);

            //4.一般情况下会作为函数参数传递 或者 作为函数返回值
            Test t = new Test();
            t.Dosomething(100, delegate ()
            {
                Console.WriteLine("随参数传入的匿名函数");
            });

            Action ac = t.GetFun();
            ac();
            t.GetFun()();

            //添加到委托或者事件容器中后 不记录 无法单独移除

            Action ac2 = delegate ()
            {
                Console.WriteLine("匿名函数1");
            };

            ac2 += delegate ()
            {
                Console.WriteLine("匿名函数2");
            };

            ac2();

            //因为匿名函数没有名字 所以无法单独移除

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
