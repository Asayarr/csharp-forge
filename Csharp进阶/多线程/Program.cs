using System.Threading;

namespace 多线程
{

    internal class Program
    {
        static bool isRunning = true;

        static object obj = new object();
        static void Main(string[] args)
        {
            Console.WriteLine("多线程");

            //1.申明一个新的线程
            Thread t = new Thread(NewThreadLogic);
            //2.启动线程
            t.Start();

            //3.设置为后台线程
            t.IsBackground = true;

            //4.关闭一个线程
            //4.1死循环中bool标识
            Console.ReadKey();

            isRunning = false;

            Console.ReadKey();
            //4.2通过县城提供方法(.Net core版本用不了)
            //t.Abort();
            //t = null;

            #region 线程之间的共享数据
            //多个线程使用的内存是共享的 都属于该应用程序（进程）
            //可以通过加锁的形式避免问题

            //lock
            //当我们在多个线程当中想要访问同样的东西 进行逻辑处理时
            //为了避免不必要的逻辑顺序执行的差错
            //lock(引用类型对象)
            while (true)
            {
                lock (obj)
                {
                    Console.SetCursorPosition(0, 1);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("●");
                }
            }
            #endregion




        }
        static void NewThreadLogic()
        {
            while (isRunning)
            {
                //5.线程休眠
                //Thread.Sleep(1000);
                //Console.WriteLine("新开线程逻辑");
                lock(obj)
                {
                    Console.SetCursorPosition(10, 5);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("■");
                }

            }
        }

    }
}
