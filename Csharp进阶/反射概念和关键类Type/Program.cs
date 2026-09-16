using System.Reflection;

namespace 反射概念和关键类Type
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

        public Test(int i, string str):this(i)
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
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("反射概念和关键类Type");

            #region Type
            //获取Type
            int a = 42;
            Type type = a.GetType();
            Console.WriteLine(type);

            Type type2 = typeof(int);
            Console.WriteLine(type2);

            Type type3 = Type.GetType("System.Int32"); //类名必须包含命名空间
            Console.WriteLine(type3);

            //获取程序集
            Console.WriteLine(type.Assembly);

            //获取类中的的所有公共成员
            Type t = typeof(Test);
            MemberInfo[] infos = t.GetMembers();
            for (int i = 0; i < infos.Length; i++)
            {
                Console.WriteLine(infos[i]);
            }

            //获取类的公共构造函数并调用
            ConstructorInfo[] ctors = t.GetConstructors();
            for (int i = 0; i < ctors.Length; i++)
            {
                Console.WriteLine(ctors[i]);
            }
            
            //得到无参构造
            ConstructorInfo info = t.GetConstructor(new Type[0]);
            //执行无参构造 没有参数传null
            Test obj = info.Invoke(null) as Test;
            Console.WriteLine(obj.j);

            //得到有参构造
            ConstructorInfo info2 = t.GetConstructor(new Type[] {typeof(int)});
            obj = info2.Invoke(new object[] { 2 }) as Test;
            Console.WriteLine(obj.str);

            ConstructorInfo info3 = t.GetConstructor(new Type[] { typeof(int), typeof(string) });
            obj = info3.Invoke(new object[] { 4, "4444444444" }) as Test;
            Console.WriteLine(obj.str);

            //获取类的公共成员变量
            FieldInfo[] fieldInfos = t.GetFields();
            for (int i = 0; i < fieldInfos.Length; i++)
            {
                Console.WriteLine(fieldInfos[i]);
            }

            FieldInfo infoJ = t.GetField("j");
            Console.WriteLine(infoJ);

            Test test = new Test();
            test.j = 100;
            test.str = "Hello";

            Console.WriteLine(infoJ.GetValue(test));

            infoJ.SetValue(test, 200);
            Console.WriteLine(infoJ.GetValue(test));

            Type TestType = typeof(Test);
            MethodInfo[] methods = TestType.GetMethods();
            for (int i = 0; i < methods.Length; i++)
            {
                Console.WriteLine(methods[i]);
            }

            MethodInfo methodInfo = TestType.GetMethod("Speak", new Type[] { typeof(string) });
            string str = "Hello World";
            //第一个参数 相当于 是哪个对象要执行这个方法
            object result = methodInfo.Invoke(obj, new object[] { str });
            Console.WriteLine(result);

            //如果是静态方法 第一个参数传null
            MethodInfo methodInfo2 = TestType.GetMethod("SpeakStatic", BindingFlags.NonPublic | BindingFlags.Static);
            methodInfo2.Invoke(null, null);
            #endregion
        }
    }
}
