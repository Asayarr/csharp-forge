namespace 协变逆变
{
    //用out修饰的泛型 只能作为返回值
    delegate T TestOut<out T>();
    //用in修饰的泛型 只能作为参数
    delegate void TestIn<in T>(T t);

    class Father
    {

    }

    class Son:Father
    {

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("协变逆变");
            //协变 父类总是能被子类替换
            TestOut<Son> os = () =>
            {
                return new Son();
            };

            TestOut<Father> of = os;
            Father f = of(); //实际上 返回的 是os里面装的函数

            //逆变 子类总是能被父类替换
            TestIn<Father> iF = (value) =>
            {

            };

            TestIn<Son> iS = iF;
            iS(new Son()); //实际上 调用的是iF里面装的函数
        }
    }
}
