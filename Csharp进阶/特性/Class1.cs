using System;
using System.Collections.Generic;
using System.Text;
using 特性;

namespace Lesson3
{
    // 继承 Attribute，类名以 Attribute 结尾（约定）
    public class AuthorAttribute : Attribute
    {
        public string Name { get; }

        // 构造函数接收参数
        public AuthorAttribute(string name)
        {
            Name = name;
        }
    }

    [Author("张三")]
    public class Doc
    {
        [Author("李四")]
        public void Write() { }
    }

    public class InfoAttribute : Attribute
    {
        //位置参数：来自"构造函数"的参数
        public string Name { get; }
        public InfoAttribute(string name) => Name = name;

        //命名参数：来自 public 的"可读写"属性/字段
        public int Version { get; set; }
        public bool Enabled { get; set; }
    }

    [Info("模块A", Version = 2, Enabled = true)]
    //    ^^^^^^^^  ^^^^^^^^^^^^^^^^^^^^^^^^
    //    位置参数        命名参数
    public class Module { }
}
