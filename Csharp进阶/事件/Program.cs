namespace 事件
{

    //申明语法：
    //访问修饰符 event 委托类型 委托变量名

    //事件是委托的封装 事件是委托的一个实例化对象
    //事件和委托的区别：
    //不能在类的外部直接调用和赋值事件
    class Test
    {
        //委托成员变量 用于存储函数
        public Action myFun;

        //事件成员变量 用于存储函数
        public event Action myEvent;

        public Test()
        {
            myFun = TestFun;
            myFun += TestFun;
            myFun -= TestFun;
            myFun();
            myFun.Invoke();
            myFun = null;

            myEvent = TestFun;
            myEvent += TestFun;
            myEvent -= TestFun;
            myEvent();
            myEvent.Invoke();
            myEvent = null;
        }

        public void TestFun()
        {
            Console.WriteLine("TestFun");
        }

        public void DoEvent()
        {
            if (myEvent != null)
            {
                myEvent();
            }
        }
    }

    class Program
    {
        
        static void Main(string[] args)
        {
            Console.WriteLine("事件");
            Test t = new Test();
            //委托可以在外部赋值
            t.myFun = null;
            t.myFun = TestFun;

            //事件是不能在外部赋值的
            //t.myEvent = null; //编译报错
            t.myFun += TestFun;
            t.myFun -= TestFun; //虽然不能直接赋值 但是可以增减

            t.myFun();
            t.myFun.Invoke();

            //t.myEvent(); //编译报错 事件不能直接调用
            //只能在类的内部封装去调用
            t.DoEvent();
        }

        static void TestFun()
        {

        }
    }
}
