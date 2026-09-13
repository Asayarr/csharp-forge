#define Unity4
#define Unity5
#define Unity2017
#define Unity2019
#undef Unity4

#define IOS
using System;

namespace 预处理指令
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("预处理指令");
            //预处理指令都是有#开头的
            #region 例如折叠代码块就是预处理指令

            #endregion

            //1
            //#define
            //#undef
            //配合#if #elif #else #endif使用

            //2
            //#if #elif #else #endif
            //和if else if else类似 但是是预处理指令
            //可以用来判断当前的编译环境
            //可以通过 逻辑或 和 逻辑与来判断多个条件
#if Unity4
            Console.WriteLine("版本为Unity4");
#elif Unity2017 || Unity2019
            Console.WriteLine("版本为Unity2017或Unity2019");
            //#warning 这个版本不合法
            //#error 这个版本不合法
#else
            Console.WriteLine("其他版本");
#endif

            //3
            //#warning #error
        }
    }
}
