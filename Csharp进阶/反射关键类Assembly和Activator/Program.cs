using System.Reflection;

namespace 反射关键类Assembly和Activator
{
    class Test
    {
        private int i = 1;
        public int j = 0;
        public string str = "123";

        public Test()
        {

        }

        public Test(int i)
        {
            this.i = i;
        }

        public Test(int i, string str) : this(i)
        {
            this.str = str;
        }

        public void Speak()
        {
            Console.WriteLine(i);
        }

        public void Speak(string s)
        {
            Console.WriteLine(s);
        }

        static void SpeakStatic()
        {
            Console.WriteLine("静态方法");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("反射关键类Assembly和Activator");
            #region Assembly
            // 当前正在执行的程序集
            Assembly cur = Assembly.GetExecutingAssembly();

            // 调用方所在程序集
            Assembly calling = Assembly.GetCallingAssembly();

            // 已加载到内存的某个程序集（按名字）
            Assembly asm = Assembly.Load("System.Text.Json");

            // 从文件按路径加载（不推荐，会有重复加载问题）
            Assembly byPath = Assembly.LoadFrom(@"D:\document\Csharp\Csharp进阶\List排序\bin\Debug\net10.0\List排序.dll");

            asm = Assembly.GetExecutingAssembly();

            // 程序集名、版本、位置
            Console.WriteLine(asm.FullName);      // 名字+版本+区域
            Console.WriteLine(asm.Location);      // dll 的实际路径

            // 列举程序集里所有类型（插件扫描的核心）
            foreach (Type t in asm.GetTypes())
                Console.WriteLine(t.FullName);

            // 按名字拿一个类型
            Type? personType = asm.GetType("ReflectionDemo.Person");

            // 读程序集级别的特性
            var attrs = asm.GetCustomAttributes();
            #endregion

            #region Activator
            Type test = typeof(Test);
            //1.无参构造
            Test obj = Activator.CreateInstance(test) as Test;
            Console.WriteLine(obj.str);
            //2.有参构造
            obj = Activator.CreateInstance(test,99) as Test;
            Console.WriteLine(obj.j);

            obj = Activator.CreateInstance(test, 55,"Hello") as Test;
            Console.WriteLine(obj.str);
            #endregion
        }
    }
}
