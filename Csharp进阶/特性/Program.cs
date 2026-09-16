#define SHOW_DEBUG
using System.Diagnostics;

namespace 特性
{
    public class Demo
    {
        // 【内置特性 Obsolete】标记为过时
        [Obsolete("OldMethod 已废弃，请改用 NewMethod")]
        public void OldMethod()
        {
            Console.WriteLine("OldMethod 执行了（特性不影响它运行）");
        }

        public void NewMethod()
        {
            Console.WriteLine("NewMethod 执行了");
        }

        [Obsolete("我是随便乱写的saffsaf")]
        public void Weird() { }
        // 【内置特性 Obsolete 的第二个参数】true = 直接编译报错，不只是警告
        //[Obsolete("彻底删除了", error: true)]
        //public void Removed() { }

        [Conditional("SHOW_DEBUG")]
        public void DebugLog(string message) { Console.WriteLine(message); }
    }

    [DebuggerDisplay("学生 {Name}，年龄 {Age}，分数 {Score}")]
    public class Student
    {
        public string Name { get; set; } = "小明";
        public int Age { get; set; } = 20;
        public double Score { get; set; } = 95.5;
    }

    class Program
    {

        //注释是给人看的 特性是给编译器看的
        //编译后保留在dll的元数据里面
        //用反射能被程序读取

        static void Main(string[] args)
        {
            var d = new Demo();

            // 这一行会在编译时产生警告：
            // warning CS0618: 'Demo.OldMethod()' 已过时: "OldMethod 已废弃..."
            // 程序仍然正常编译、正常运行！
            d.OldMethod();

            d.NewMethod();

            d.Weird();

            Console.WriteLine("\n结论：特性只是'标签'，编译器读它来警告你，");
            Console.WriteLine("     它本身并不改变方法的行为。");

            d.DebugLog("123");

            Console.WriteLine("===== 例3：[DebuggerDisplay]（运行看不到效果）=====");
            var stu = new Student();
            Console.WriteLine($"  普通方式打印: {stu.Name}, {stu.Age}, {stu.Score}");
            Console.WriteLine();
        }
    }
}
