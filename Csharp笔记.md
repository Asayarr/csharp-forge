# C# 学习笔记

---

## 一、语法基础

### 1.1 控制台输入输出

`Console.WriteLine()` 输出内容并换行，`Console.Write()` 输出内容不换行，`Console.ReadLine()` 读取用户输入（返回 `string`）。

```csharp
Console.WriteLine("Hello World");
Console.Write("请输入你的名字：");
string name = Console.ReadLine();
Console.WriteLine("你好，" + name);
```

### 1.2 变量与数据类型

变量必须先声明再使用。C# 是强类型语言，声明时需指定类型。

| 类型 | 说明 | 示例 |
|------|------|------|
| `int` | 32位有符号整数 | `int a = 10;` |
| `byte` | 8位无符号整数(0-255) | `byte b = 25;` |
| `float` | 32位浮点数（需加 `f` 后缀） | `float f = 3.14f;` |
| `bool` | 布尔值 | `bool flag = true;` |
| `char` | 单个字符（单引号） | `char c = 'A';` |
| `string` | 字符串（双引号） | `string s = "hello";` |

```csharp
int i = 0;
byte bt = 25;
float f = 3.14159f;      // float 必须加 f 后缀
bool flag = true;
char c = '1';             // char 只能存一个字符
string str = "Hello";
str = "可以重新赋值";

// 一行声明多个变量
int a1 = 1, a2 = 2, a3 = 3;
```

### 1.3 数据类型大小

使用 `sizeof()` 获取值类型占用的字节数。

```csharp
int sbyteSize = sizeof(sbyte);   // 1
int intSize = sizeof(int);       // 4
int shortSize = sizeof(short);   // 2
int longSize = sizeof(long);     // 8
```

常见类型大小：

| 类型 | 字节数 | 范围 |
|------|--------|------|
| `sbyte` | 1 | -128 ~ 127 |
| `short` | 2 | -32768 ~ 32767 |
| `int` | 4 | -21亿 ~ 21亿 |
| `long`  | 8 | 极大范围 |
| `float` | 4 | 约7位精度 |
| `double` | 8 | 约15位精度 |

**浮点数精度陷阱**：浮点数以二进制存储，十进制小数（如 0.1）无法精确表示，运算会累积误差。

```csharp
double x = 1.0 - 0.1 - 0.1 - 0.1 - 0.1 - 0.1;
Console.WriteLine(x);   // 0.5000000000000001（不是精确的 0.5）
```

> 涉及金额等需要精确计算的场景，应使用 `decimal` 类型（精度更高，无此类误差）。

### 1.4 常量

`const` 声明的变量必须在定义时初始化，之后不可修改。

```csharp
const int a = 0;
Console.WriteLine(a);
// a = 1;   // 编译错误：常量不可修改
```

### 1.5 转义字符与逐字字符串

| 转义符 | 含义 |
|--------|------|
| `\"` | 双引号 |
| `\n` | 换行 |
| `\\` | 反斜杠 |
| `\t` | 制表符 |
| `\a` | 警报声 |

使用 `@` 前缀可忽略转义，称为**逐字字符串**，常用于文件路径。

```csharp
string str = "a s\"\n123132141\\";
Console.WriteLine(str);

str = @"你\t好";   // 逐字字符串，\t 被当作普通字符输出
Console.WriteLine(str);  // 输出：你\t好（不会变成制表符）
```

### 1.6 类型转换

**隐式转换**：大范围类型可以隐式接收小范围类型的值（自动安全转换）。转换方向：`long` ← `int` ← `short` ← `sbyte`

```csharp
long l = 1;
int i = 0;
sbyte sb = 13;
short s = 2;

l = i;   // int → long 隐式转换 OK
i = s;   // short → int 隐式转换 OK
s = sb;  // sbyte → short 隐式转换 OK
```

**显式转换（强制转换）**：大范围转小范围可能溢出或丢精度，必须用 `(类型)` 强转，风险由程序员承担。

```csharp
// 强制转换 —— 小范围装大范围
int i = 100;
short s = (short)i;        // OK，100 在 short 范围内

long l = 3000000000;       // 超过 int 范围
int j = (int)l;            // 溢出！结果不确定，需谨慎

// 浮点 → 整数：直接截断小数部分（不四舍五入）
double d = 3.99;
int k = (int)d;            // 3（丢弃小数）
```

**字符串与数值互转：**

```csharp
// string → 数值
int a = int.Parse("123");              // 解析失败会抛异常
float b = float.Parse("3.14");

// 数值 → string
string s1 = 123.ToString();
string s2 = 3.14f.ToString();
```

> 三种方式对比：隐式转换自动安全；显式转换 `(类型)` 可能溢出需谨慎；`int.Parse` / `Convert.ToInt32` 处理字符串转数值。
### 1.7 随机数

使用 `Random` 类生成随机数。`Next(max)` 返回 `[0, max)` 范围内的整数。

```csharp
Random r = new Random();
int i = r.Next(20);      // 0 到 19 之间的随机整数
Console.WriteLine(i);
int damage = r.Next(5, 15);  // 5 到 14 之间
```


---

## 二、流程控制

### 2.1 算术运算符

| 运算符 | 含义 | 示例 |
|--------|------|------|
| `+` | 加 | `a + b` |
| `-` | 减 | `a - b` |
| `*` | 乘 | `a * b` |
| `/` | 除（整数相除得整数） | `a / b` |
| `%` | 取余 | `a % b` |

**自增/自减**：`++` 和 `--`。前置（`++a`）先加后用，后置（`a++`）先用后加。

```csharp
int a = 10, b = 20;

int r1 = ++a + b;    // a先变11, 再算 11+20 = 31
a = 10; b = 20;
int r2 = a + b++;    // 先算 10+20 = 30, b再变21
a = 10; b = 20;
int r3 = a++ + ++b;  // 10 + 21 = 31, a再变11
```

**变量交换**（两种方法）：

```csharp
// 方法1：借第三变量
int temp = a; a = b; b = temp;

// 方法2：算术交换
a = a + b; b = a - b; a = a - b;
```

### 2.2 逻辑运算符与短路求值

| 运算符 | 含义 |
|--------|------|
| `&&` | 逻辑与（两边都为 true 才为 true） |
| `\|\|` | 逻辑或（任意一边为 true 即为 true） |
| `!` | 逻辑非（取反） |

**关键：短路求值**

- `A && B`：如果 A 为 `false`，B 不会被执行（结果已确定为 false）
- `A || B`：如果 A 为 `true`，B 不会被执行（结果已确定为 true）

```csharp
int i = 1;
bool result = i > 0 || ++i > 2;
// i > 0 为 true，右边 ++i 不会执行
Console.WriteLine(result);  // True
Console.WriteLine(i);       // 1（i 没有被自增）
```

### 2.3 三目运算符

`条件 ? 值1 : 值2` —— 条件为真返回值1，为假返回值2。

```csharp
string str = true ? "你好" : "好在哪？";
Console.WriteLine(str);  // 输出：你好
```

### 2.4 位运算符

对整数的二进制位进行操作。

| 运算符 | 含义 | 示例 |
|--------|------|------|
| `&` | 按位与 | `5 & 3` = 1 |
| `\|` | 按位或 | `5 \| 3` = 7 |
| `^` | 按位异或 | `5 ^ 3` = 6 |
| `~` | 按位取反 | `~5` = -6 |
| `<<` | 左移 | `5 << 1` = 10 |
| `>>` | 右移 | `5 >> 1` = 2 |

```csharp
int a = 5, b = 5;
int c = a & b;      // 0101 & 0101 = 0101 = 5
Console.WriteLine(c);
```

### 2.5 条件语句

**if-else：**

```csharp
Console.WriteLine("请输入你的名字");
string str = Console.ReadLine();
if (str != null && str.Equals("张三", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("你好，管理员");
}
else
{
    Console.WriteLine("你好，访客");
}
```

> **注意**：字符串比较用 `.Equals()` 方法。`StringComparison.OrdinalIgnoreCase` 忽略大小写。

**switch-case：**

```csharp
int a = 1;
switch (a)
{
    case 1:
        Console.WriteLine("一");
        break;
    case 2:
        Console.WriteLine("二");
        break;
    default:
        Console.WriteLine("其他");
        break;
}
```

每个 `case` 必须以 `break` 结尾（C# 不允许 `case` 穿透），`default` 是可选的。

### 2.6 循环语句

**while 循环**：先判断条件，满足则执行。

```csharp
int a = 10;
while (a > 5)
{
    a -= 2;   // 等价于 a = a - 2
}
Console.WriteLine(a);  // 4
```

**for 循环**：适合已知循环次数的情况。

```csharp
for (int i = 0; i < 10; i++)
{
    Console.WriteLine(i);
}
```

### 2.7 异常处理

`try-catch-finally`：用于捕获和处理运行时的异常。`finally` 块无论是否发生异常都会执行。

```csharp
try
{
    string str = Console.ReadLine();
    int i = int.Parse(str);        // 输入非法字符会抛异常
    Console.WriteLine(i);
}
catch
{
    Console.WriteLine("请输入合法数字");
}
finally
{
    Console.WriteLine("程序结束");  // 始终执行
}
```

---

## 三、复合数据类型

### 3.1 字符串操作

**string.Format 格式化：**

```csharp
string str = string.Format("迎面走来的{0}让{1}如此心动，这种感觉{2}曾未有", "你", "我", "我");
Console.WriteLine(str);

// Console.WriteLine 也支持直接使用占位符
Console.WriteLine("我叫{0}，今年{1}岁", "李四", 18);
```

**索引访问与遍历：**

```csharp
string str = "Hello, World!";
Console.WriteLine(str[0]);           // 'H' — 索引访问，类似 Python

// 转为 char 数组
char[] chars = str.ToCharArray();
Console.WriteLine(chars[1]);         // 'e'

// 遍历每个字符
for (int i = 0; i < str.Length; i++)
{
    Console.WriteLine(str[i]);
}
```

**查找：**

```csharp
string str = "Hello, World!";

// 正向查找
int index = str.IndexOf('o');        // 4（第一个 'o' 的位置）
index = str.IndexOf("World");        // 7（子串位置）
index = str.IndexOf("S");            // -1（未找到）

// 反向查找
str = "我是一个字符串，我是一个字符串";
index = str.LastIndexOf("字符串");    // 12（最后一个匹配的位置）
```

**移除与替换：**

```csharp
string str = "我是张三张三";

// 移除
str = str.Remove(4);                 // "我是张三"（移除索引4及之后）
str = str.Remove(2, 2);              // "我是"（从索引2开始移除2个字符）

// 替换
str = "我是张三张三";
str = str.Replace("张三", "李四");     // "我是李四李四"
```

**大小写转换：**

```csharp
string str = "Hello World";
str = str.ToUpper();                 // "HELLO WORLD"
str = str.ToLower();                 // "hello world"
```

**截取（Substring）：**

```csharp
string str = "Hello, World!";
str = str.Substring(7);              // "World!"（从索引7到末尾）
str = str.Substring(1, 5);           // "ello,"（从索引1起取5个字符）
```

> `Substring` 不能越界（out of range），截取前注意检查长度。

**切割（Split）：**

```csharp
string str = "1,2,3,4,5,6,7,8,9";
string[] parts = str.Split(',');     // 以逗号为分隔符切割
foreach (string s in parts)
    Console.WriteLine(s);            // 依次输出 1 到 9
```

### 3.2 StringBuilder

`string` 是不可变的，每次修改（拼接、替换等）都会创建新对象，频繁操作时性能差。`StringBuilder` 位于 `System.Text` 命名空间，是**可变字符串**，适合频繁修改的场景。

```csharp
using System.Text;

// 创建
StringBuilder sb = new StringBuilder("123123123");
StringBuilder sb2 = new StringBuilder("hello", 100);  // 指定初始容量

// 容量 — 不需重新分配内存时可容纳的字符数，初始默认 16
Console.WriteLine(sb.Capacity);
```

**增删查改替换：**

| 方法 | 说明 |
|------|------|
| `Append(str)` | 末尾追加字符串 |
| `AppendFormat("{0}{1}", a, b)` | 格式化追加 |
| `Insert(index, str)` | 在指定索引处插入 |
| `Remove(index, count)` | 从索引处移除 count 个字符 |
| `this[index]` | 读取 / 修改指定位置字符 |
| `Replace(old, new)` | 替换所有匹配字符串 |
| `Clear()` | 清空内容 |

```csharp
StringBuilder sb = new StringBuilder("123123123");

// 增
sb.Append("456");                    // "123123123456"
sb.AppendFormat("{0}{1}", 100, 999); // "123123123456100999"
// 容量不足时自动扩容（翻倍）

// 插入
sb.Insert(3, "插入的内容");           // "123插入的内容123123456100999"

// 删
sb.Remove(3, 5);                     // 移除刚插入的5个字符

// 查 / 改
Console.WriteLine(sb[0]);            // '1'
sb[0] = 'X';                         // 修改第一个字符

// 替换
sb.Replace("123", "ABC");            // 所有 "123" → "ABC"

// 清空
sb.Clear();

// 比较
sb.Append("123123");
if (sb.Equals("123123"))             // 内容比较
    Console.WriteLine("字符串相等");
```

> `StringBuilder` 的 `Equals` 比较的是内容而非引用，和 `string` 行为一致。

---

### 3.3 值类型 vs 引用类型

这是 C# 中区分数据类型的两大类：

| | 值类型 | 引用类型 |
|------|------|------|
| **存储位置** | 栈(Stack) | 堆(Heap)，栈上存引用指针 |
| **赋值行为** | 复制值，独立副本 | 复制引用，指向同一对象 |
| **典型类型** | `int`, `float`, `bool`, `struct`, `enum` | `string`, `class`, `int[]`, `object` |

```csharp
// 值类型：赋值是独立拷贝
int a = 0;
int b = a;
b = 999;
Console.WriteLine(a);  // 0，a 不受影响

// 引用类型：赋值是共享同一对象
int[] arr = new int[] { 1, 2, 3, 4 };
int[] arr2 = arr;
arr2[0] = 999;
Console.WriteLine(arr[0]);  // 999，arr 和 arr2 指向同一数组

// 用 new 断开引用
arr2 = new int[] { 1, 2, 3, 4 };
Console.WriteLine(arr[0]);  // 999，arr 不受影响
```

### 3.4 特殊的引用类型 string

**string 是引用类型，但用起来像值类型：**

```csharp
string str1 = "hello";
string str2 = str1;       // 复制的是引用
Console.WriteLine(str1 == str2);   // True（内容相等）

str2 = "world";           // str2 指向新的字符串对象
Console.WriteLine(str1);  // hello（str1 不受影响）
```

**不可变性：** 字符串内容不可变！任何"修改"都是创建新对象。

```csharp
string s = "abc";
s = s + "def";            // 实际是创建新对象"abcdef"，s 指向它
Console.WriteLine(s);
```

**字符串驻留（常量池）：** 编译期确定的相同内容字符串指向同一对象。

```csharp
string a = "hello";
string b = "hello";
Console.WriteLine(ReferenceEquals(a, b));   // True（常量池同一个）

string d = "hel";
string e = d + "lo";              // 运行时拼接 → 新对象
Console.WriteLine(ReferenceEquals(a, e));   // False
```

**比较：`==` 和 `Equals` 比较内容，`ReferenceEquals` 比较引用：**

```csharp
string x = "abc";
string y = "ab" + "c";
Console.WriteLine(x == y);                 // True（内容相等）
Console.WriteLine(x.Equals(y));            // True（内容相等）
Console.WriteLine(ReferenceEquals(x, y));  // True（常量池同一个）

// 忽略大小写比较
string m = "Hello";
string n = "hello";
Console.WriteLine(m.Equals(n, StringComparison.OrdinalIgnoreCase));  // True
```

**与 char 数组互转：**

```csharp
string str = "hello";
char[] chars = str.ToCharArray();   // string → char[]
Console.WriteLine(chars[0]);        // 'h'

string newStr = new string(chars);  // char[] → string
Console.WriteLine(newStr);          // hello
```

> 重点：字符串 `==` 比较的是**内容**（编译器特殊处理），而普通引用类型 `==` 默认比较引用。string 的不可变性让"修改"字符串实际是换新对象，频繁拼接用 `StringBuilder`（见 3.2）。

### 3.5 数组

数组按**维度**可分为一维数组、二维数组、交错数组三种：

#### 3.5.I 一维数组

数组是定长的同类型元素集合。声明时必须指定类型，长度确定后不可变。

**五种声明方式：**

```csharp
int[] arr1;                           // 仅声明，未初始化
int[] arr2 = new int[5];              // 长度为5的空数组（元素为0）
int[] arr3 = new int[5] { 1, 2, 3, 4, 5 };  // 声明大小并初始化
int[] arr4 = new int[] { 1, 2, 3, 4 };      // 初始化列表推断大小
int[] arr5 = { 10, 9, 41, 421 };            // 最简写法
```

**常用操作：**

```csharp
int[] array = { 1, 2, 3, 4, 5 };

Console.WriteLine(array.Length);  // 获取长度：5
Console.WriteLine(array[0]);      // 访问元素：1 （索引从0开始）
array[1] = 99;                    // 修改元素

// 遍历
for (int i = 0; i < array.Length; i++)
{
    Console.WriteLine(array[i]);
}
```

**动态增删**（C# 数组不可变长，需手动创建新数组）：

```csharp
// 增加元素
int[] newArray = new int[array.Length + 1];
for (int i = 0; i < array.Length; i++)
    newArray[i] = array[i];
newArray[newArray.Length - 1] = 6;
array = newArray;  // 指向新数组
```

#### 3.5.II 二维数组

二维数组是**两个下标**的数组（表格：行、列）。声明时同时指定行数和列数。

**四种声明方式：**

```csharp
int[,] arr1 = new int[2, 3];                    // 2行3列，元素默认0
int[,] arr2 = new int[2, 3] { { 1, 2, 3 }, { 4, 5, 6 } };   // 声明并初始化
int[,] arr3 = new int[,] { { 1, 2 }, { 3, 4 }, { 5, 6 } };  // 由初始化列表推断
int[,] arr4 = { { 1, 2, 3 }, { 4, 5, 6 } };                // 最简写法
```

**访问与遍历：**

```csharp
// 通过 [行, 列] 访问
Console.WriteLine(arr2[0, 0]);   // 1（第0行第0列）
Console.WriteLine(arr2[1, 2]);   // 6（第1行第2列）
arr2[1, 1] = 99;                 // 修改

// 获取各维度长度
Console.WriteLine(arr2.GetLength(0));   // 2（行数）
Console.WriteLine(arr2.GetLength(1));   // 3（列数）

// 遍历方式1：两层 for 循环（外层行、内层列）
for (int i = 0; i < arr2.GetLength(0); i++)
{
    for (int j = 0; j < arr2.GetLength(1); j++)
    {
        Console.Write(arr2[i, j] + " ");
    }
    Console.WriteLine();
}

// 遍历方式2：foreach 按行优先顺序遍历所有元素
foreach (int item in arr2)
    Console.Write(item + " ");
```

#### 3.5.III 交错数组

交错数组（锯齿数组）是**数组的数组**：每个"行"是一个独立的数组，**每行的长度可以不同**。

```csharp
// 声明：先指定行数，每行再各自 new
int[][] arr1 = new int[3][];
arr1[0] = new int[2];          // 第0行 2 个元素
arr1[1] = new int[4];          // 第1行 4 个元素
arr1[2] = new int[3];          // 第2行 3 个元素

// 声明并初始化
int[][] arr2 = new int[][]
{
    new int[] { 1, 2 },
    new int[] { 3, 4, 5 },
    new int[] { 6, 7, 8, 9 }
};
```

**访问与遍历：**

```csharp
// 通过 [行][列] 访问（注意与二维数组 [,] 的写法区别）
Console.WriteLine(arr2[0][0]);   // 1
Console.WriteLine(arr2[1][2]);   // 5
arr2[2][1] = 99;

// 长度：Length 是行数，每行有自己的 Length
Console.WriteLine(arr2.Length);       // 3（行数）
Console.WriteLine(arr2[0].Length);    // 2（第0行元素个数）

// 遍历：外层遍历行，内层遍历当前行
for (int i = 0; i < arr2.Length; i++)
{
    for (int j = 0; j < arr2[i].Length; j++)
        Console.Write(arr2[i][j] + " ");
    Console.WriteLine();
}

// foreach
foreach (int[] row in arr2)
{
    foreach (int item in row)
        Console.Write(item + " ");
    Console.WriteLine();
}
```

> **二维数组 vs 交错数组**：二维数组 `int[,]` 是矩形（每行列数相同），用 `[行,列]` 和 `GetLength()`；交错数组 `int[][]` 是锯齿形（每行可不同长度），用 `[行][列]` 和 `Length`。

### 3.6 枚举

`enum` 是一组命名的整数常量，默认从 0 开始递增。约定命名前缀为 `E_` 或 `E`。

```csharp
// 命名空间内声明
enum E_MonsterType
{
    Normal,  // 0
    Boss,    // 1
}

enum E_PlayerType
{
    Main,   // 0
    Other,  // 1
}
```

**枚举与整数/字符串互转：**

```csharp
E_PlayerType playerType = E_PlayerType.Main;

int i = (int)playerType;           // 枚举 → int：0
string str = playerType.ToString(); // 枚举 → string："Main"

// 解析字符串为枚举
E_PlayerType type = (E_PlayerType)Enum.Parse(typeof(E_PlayerType), "Other");
```

**枚举配合 switch：**

```csharp
switch (monsterType)
{
    case E_MonsterType.Normal:
        Console.WriteLine("普通怪物");
        break;
    case E_MonsterType.Boss:
        Console.WriteLine("Boss怪物");
        break;
}
```

### 3.7 结构体

`struct` 是**值类型**（存储在栈上），适合表示轻量级数据对象。声明在 `namespace` 或 `class` 内部。

```csharp
struct Student
{
    // 字段 — 结构体中不能直接初始化
    public int age;
    public bool sex;
    public int number;
    public string name;

    // 方法
    public void Speak()
    {
        Console.WriteLine("我叫{0}，今年{1}岁", name, age);
    }

    // 构造函数
    public Student(int age, bool sex, int number, string name)
    {
        this.age = age;
        this.sex = sex;
        this.number = number;
        this.name = name;
    }
}
```

**使用方式：**

```csharp
// 方式1：逐字段赋值
Student s1;
s1.age = 10;
s1.sex = false;
s1.number = 1;
s1.name = "李四";
s1.Speak();

// 方式2：构造函数初始化
Student s2 = new Student(18, true, 2, "王五");
```

### 3.8 结构体与类的区别

| | 结构体（`struct`） | 类（`class`） |
|---|------|------|
| **类型** | 值类型 | 引用类型 |
| **存储位置** | 栈 | 堆（栈上存引用） |
| **赋值行为** | 复制整个数据，独立副本 | 复制引用，指向同一对象 |
| **继承** | 不能继承（隐式密封），只能实现接口 | 支持单继承 + 多接口 |
| **默认构造函数** | 不能自定义无参构造函数 | 可以自定义无参构造函数 |
| **析构函数** | 不允许 | 允许 |
| **字段初始化** | 不能直接初始化实例字段 | 可以直接初始化 |
| **适用场景** | 小型轻量数据（点、矩形、颜色） | 复杂对象、需要继承和引用语义 |

```csharp
// 值类型行为 — 赋值是独立拷贝
struct Point { public int X; public int Y; }

Point p1 = new Point { X = 1, Y = 2 };
Point p2 = p1;
p2.X = 100;
Console.WriteLine(p1.X);  // 1 — p1 不受影响

// 对比 class — 赋值共享引用
class PointClass { public int X; public int Y; }

PointClass c1 = new PointClass { X = 1, Y = 2 };
PointClass c2 = c1;
c2.X = 100;
Console.WriteLine(c1.X);  // 100 — c1 被修改
```

> 选择原则：数据量小、频繁创建、不需要继承 → `struct`；否则用 `class`。

---

## 四、排序算法

### 4.1 选择排序

经典排序算法：每一轮找到未排序部分的最大（小）值，放到已排序位置。

```csharp
int[] arr = new int[] { 8, 7, 1, 5, 6, 2, 4, 3, 9 };

for (int j = 0; j < arr.Length; j++)
{
    int index = 0;
    for (int i = 1; i < arr.Length - j; i++)
    {
        if (arr[index] < arr[i])
            index = i;     // 找到最大值的位置
    }
    // 将最大值交换到当前未排序部分的末尾
    if (index != arr.Length - 1 - j)
    {
        int temp = arr[index];
        arr[index] = arr[arr.Length - 1 - j];
        arr[arr.Length - 1 - j] = temp;
    }
}
```

### 4.2 冒泡排序

经典排序算法：**相邻元素两两比较，大的往后移（升序）**，每一轮把当前未排序部分的最大值"冒泡"到末尾。

```csharp
int[] arr = new int[] { 8, 7, 1, 5, 6, 2, 4, 3, 9 };

// 外层：共 n-1 轮
for (int i = 0; i < arr.Length - 1; i++)
{
    // 内层：相邻比较，把最大的移到末尾
    // 每轮结束，末尾 i+1 个元素已排好序，无需再比较
    for (int j = 0; j < arr.Length - 1 - i; j++)
    {
        if (arr[j] > arr[j + 1])
        {
            // 交换相邻元素
            int temp = arr[j];
            arr[j] = arr[j + 1];
            arr[j + 1] = temp;
        }
    }
}
```

### 4.3 插入排序

**原理：**

把数组分成"已排序"和"未排序"两部分。每次从未排序部分取第一个元素，**从后往前**与已排序部分比较，插入到正确位置（比它大的元素依次后移）。

像打扑克牌整理手牌：拿到新牌，从右往左比对，插到合适的位置。

```
初始：  [8] 7 1 5 6 2 4 3 9     ← [8] 视为已排序
第1轮： 取 7，比 8 小 → 8 后移，7 插到前面
        [7 8] 1 5 6 2 4 3 9
第2轮： 取 1，比 8、7 都小 → 依次后移，1 插到最前
        [1 7 8] 5 6 2 4 3 9
...以此类推，直到全部有序
```

```csharp
int[] arr = new int[] { 8, 7, 1, 5, 6, 2, 4, 3, 9 };

// 从第2个元素开始（第1个元素视为已排序）
for (int i = 1; i < arr.Length; i++)
{
    int current = arr[i];      // 待插入的元素
    int j = i - 1;             // 从已排序部分的最后一个开始比较

    // 比 current 大的元素都往后移一位
    while (j >= 0 && arr[j] > current)
    {
        arr[j + 1] = arr[j];
        j--;
    }

    // 空出来的位置放 current
    arr[j + 1] = current;
}
```

**特点：**

| 项目 | 说明 |
|------|------|
| **时间复杂度** | 平均/最坏 O(n²)，**最好 O(n)**（数组已有序时只比较不移动） |
| **空间复杂度** | O(1)（原地排序） |
| **稳定性** | 稳定 |
| **优势** | 对**近乎有序**的数据效率很高；数据量小时比选择/冒泡快 |

### 4.4 希尔排序

**原理：**

插入排序的改进版。插入排序每次只能把元素往前挪一位，效率低；希尔排序**先按较大的增量（gap）分组做插入排序**，让元素能"大步"移动，再逐渐缩小增量，最后增量为 1 时做一次普通插入排序。

```
以 gap 折半为例（数组长度 9）：

gap = 4：每隔 4 个元素为一组，组内插入排序
         8 7 1 5 [6] 2 4 3 [9]  →  组内比较 8↔6、7↔2、1↔4、5↔3 …
         结果：6 2 1 3 8 7 4 5 9

gap = 2：每隔 2 个为一组，组内插入排序（元素已比较接近有序）
         结果：1 2 4 3 6 5 8 7 9

gap = 1：就是普通插入排序（数据已基本有序，很快完成）
         结果：1 2 3 4 5 6 7 8 9
```

```csharp
int[] arr = new int[] { 8, 7, 1, 5, 6, 2, 4, 3, 9 };

// gap：增量，每次折半
for (int gap = arr.Length / 2; gap > 0; gap /= 2)
{
    // 对每个分组做插入排序（相邻元素间隔 gap）
    for (int i = gap; i < arr.Length; i++)
    {
        int current = arr[i];
        int j = i - gap;

        while (j >= 0 && arr[j] > current)
        {
            arr[j + gap] = arr[j];   // 后移 gap 位
            j -= gap;
        }

        arr[j + gap] = current;
    }
}
```

> **与插入排序的关系**：代码结构和插入排序几乎一样，只是把 `1` 换成了 `gap`。gap = 1 时就是普通插入排序。

**特点：**

| 项目 | 说明 |
|------|------|
| **时间复杂度** | 约 O(n^1.3)，优于插入排序；取决于增量序列的选取 |
| **空间复杂度** | O(1)（原地排序） |
| **稳定性** | **不稳定**（相同元素可能因跨组移动而改变相对顺序） |
| **优势** | 相比插入排序大幅减少元素移动次数，中等规模数据效率好 |

### 4.5 归并排序

**原理：**

**分治法（分而治之）**，分两步：

1. **分**：把数组不断对半拆开，直到每组只剩 1 个元素（1 个元素天然有序）
2. **治**：把两个**有序**的小组合并成一个有序的大组，逐层向上合并，直到合成完整数组

```
分：                       [8 7 1 5 6 2 4 3 9]
                    ┌──────────┴──────────┐
                [8 7 1 5]              [6 2 4 3 9]
              ┌────┴────┐            ┌────┴────┐
           [8 7]      [1 5]       [6 2]      [4 3 9]
          ┌─┴─┐      ┌─┴─┐       ┌─┴─┐      ┌──┴──┐
         [8] [7]    [1] [5]     [6] [2]    [4]  [3 9]

治（合并相邻两组为有序）：自底向上两两合并，最终得到完全有序数组
```

```csharp
// 对整个数组做归并排序
MergeSort(arr, 0, arr.Length - 1);

/// <summary>
/// 归并排序（递归）：把 arr[left..right] 排成有序
/// </summary>
static void MergeSort(int[] arr, int left, int right)
{
    // 递归终止条件：只剩一个元素（或没有），天然有序
    if (left >= right)
        return;

    int mid = (left + right) / 2;

    MergeSort(arr, left, mid);          // 排左半部分
    MergeSort(arr, mid + 1, right);     // 排右半部分

    Merge(arr, left, mid, right);       // 合并两个有序部分
}

/// <summary>
/// 合并：把 arr[left..mid] 和 arr[mid+1..right] 两个有序段合并成一个有序段
/// </summary>
static void Merge(int[] arr, int left, int mid, int right)
{
    // 临时数组存放合并结果
    int[] temp = new int[right - left + 1];

    int i = left;        // 左半部分的指针
    int j = mid + 1;     // 右半部分的指针
    int k = 0;           // 临时数组的指针

    // 两边都比较，谁小先放谁
    while (i <= mid && j <= right)
    {
        if (arr[i] <= arr[j])
            temp[k++] = arr[i++];
        else
            temp[k++] = arr[j++];
    }

    // 把左边剩下的接上
    while (i <= mid)
        temp[k++] = arr[i++];

    // 把右边剩下的接上
    while (j <= right)
        temp[k++] = arr[j++];

    // 把临时数组拷回原数组
    for (int m = 0; m < temp.Length; m++)
    {
        arr[left + m] = temp[m];
    }
}
```

**合并过程示例**（合并 `[1 5]` 和 `[2 6]`）：

```
左：[1 5]   右：[2 6]   临时：[]

比较 1 和 2 → 1 小，取 1        temp = [1]
比较 5 和 2 → 2 小，取 2        temp = [1 2]
比较 5 和 6 → 5 小，取 5        temp = [1 2 5]
右边还剩 6，接上                temp = [1 2 5 6]
拷回原数组 → [1 2 5 6]
```

**特点：**

| 项目 | 说明 |
|------|------|
| **时间复杂度** | O(n log n)（分 log n 层，每层合并 O(n)），**比选择/冒泡/插入排序快得多** |
| **空间复杂度** | O(n)（需要临时数组，这是它的代价） |
| **稳定性** | 稳定（合并时 `<=` 保证相等元素保持原顺序） |
| **适用** | 数据量大、对稳定性有要求；缺点是需要额外空间 |

**五种排序算法对比：**

| 算法 | 平均时间复杂度 | 空间 | 稳定性 | 核心思路 |
|------|--------------|------|--------|----------|
| 选择排序 | O(n²) | O(1) | 不稳定 | 每轮找最大/小值交换到边缘 |
| 冒泡排序 | O(n²) | O(1) | 稳定 | 相邻两两比较，大的往后冒 |
| 插入排序 | O(n²) | O(1) | 稳定 | 取元素插入已排序部分的正确位置 |
| 希尔排序 | ~O(n^1.3) | O(1) | 不稳定 | 按增量分组做插入排序，逐步缩小增量 |
| 归并排序 | O(n log n) | O(n) | 稳定 | 分治：拆到单个元素，再两两合并 |

## 五、方法与函数

### 5.1 函数

**概念：**

函数（方法）是执行特定任务的代码块，通过函数名调用。定义在类中称为**成员方法**，定义在 `Program` 里配合 `static` 使用。

**语法结构：**

```
访问修饰符 + 返回类型 + 函数名(参数列表) { 函数体 }
```

```csharp
// 无参无返回值
static void SayHello()
{
    Console.WriteLine("你好");
}

// 有参无返回值
static void SayHi(string name)
{
    Console.WriteLine("你好，" + name);
}

// 无参有返回值
static int GetTen()
{
    return 10;
}

// 有参有返回值
static int Add(int a, int b)
{
    return a + b;
}

// 返回值为 void 表示不返回任何东西
```

**调用：**

```csharp
SayHello();                    // 你好
SayHi("李四");                  // 你好，李四
int sum = Add(3, 5);           // 8
```

**参数传递方式：**

```csharp
// 值类型参数：传的是值的副本，函数内修改不影响外部
int num = 10;
ChangeNum(num);
Console.WriteLine(num);        // 10（不受影响）

static void ChangeNum(int x)
{
    x = 999;
}

// 引用类型参数：传的是引用，函数内修改会影响外部
int[] arr = { 1, 2, 3 };
ChangeArr(arr);
Console.WriteLine(arr[0]);     // 99（被修改）

static void ChangeArr(int[] a)
{
    a[0] = 99;
}
```

> 值类型传副本、引用类型传引用，是理解函数参数的核心。

### 5.2 ref 和 out

**ref（按引用传递，双向）：** 函数内修改会反映到外部。**使用前必须先初始化**。

```csharp
static void AddOne(ref int num)
{
    num += 1;
}

static void Swap(ref int a, ref int b)
{
    int temp = a;
    a = b;
    b = temp;
}

int num = 10;
AddOne(ref num);       // 调用时也要写 ref
Console.WriteLine(num); // 11（被修改）

int x = 3, y = 5;
Swap(ref x, ref y);
Console.WriteLine(x);  // 5
Console.WriteLine(y);  // 3
```

**out（只出不进，单向）：** 函数必须给 out 参数赋值。**使用前不用初始化**。

```csharp
// out 常用于"尝试解析"模式：返回是否成功 + 结果
static bool TryParseInt(string str, out int result)
{
    result = 0;
    try
    {
        result = int.Parse(str);
        return true;
    }
    catch
    {
        return false;
    }
}

if (TryParseInt("123", out int r))
{
    Console.WriteLine("解析成功：" + r);
}
else
{
    Console.WriteLine("解析失败");
}

// out 可以"一次性返回多个值"
static void GetMinMax(int[] arr, out int min, out int max)
{
    min = arr[0];
    max = arr[0];
    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] < min) min = arr[i];
        if (arr[i] > max) max = arr[i];
    }
}

int[] nums = { 3, 1, 4, 1, 5, 9, 2, 6 };
GetMinMax(nums, out int min, out int max);
Console.WriteLine("最小值：" + min);   // 1
Console.WriteLine("最大值：" + max);   // 9
```

> **ref vs out**：`ref` 双向（进可传值、出可带值），调用前必须初始化；`out` 只出不进，调用前不用初始化，函数内必须赋值。共同点：都是按引用传递，函数内修改影响外部。

### 5.3 变长参数与默认值

**默认参数值**：给参数指定默认值，调用时可省略。

**params（变长参数）**：允许向方法传递任意数量的同类型参数。

```csharp
// 默认参数值
void PrintInfo(string name, int age = 18)
{
    Console.WriteLine("{0}，{1}岁", name, age);
}
PrintInfo("李四");           // age 使用默认值 18
PrintInfo("李四", 25);       // age 指定为 25

// params 变长参数
void TestFun(params int[] array)
{
    for (int i = 0; i < array.Length; i++)
        Console.WriteLine(array[i]);
}
TestFun(1, 2, 3, 4, 5);  // 传入任意多个参数
```

### 5.4 函数重载

**概念：** 函数名相同，**参数列表不同**（个数、类型、顺序不同）。编译器根据实参自动匹配对应版本。

```csharp
static int Add(int a, int b)
{
    return a + b;
}

static int Add(int a, int b, int c)   // 参数个数不同
{
    return a + b + c;
}

static float Add(float a, float b)    // 参数类型不同
{
    return a + b;
}

static string Add(string a, string b) // 参数类型不同
{
    return a + b;
}

// 调用：编译器自动匹配
int r1 = Add(1, 2);                // 匹配两个 int → 3
int r2 = Add(1, 2, 3);             // 匹配三个 int → 6
float r3 = Add(1.5f, 2.5f);        // 匹配两个 float → 4
string r4 = Add("hello", "world"); // 匹配两个 string → helloworld
```

> **重载只看参数列表，与返回类型无关**——只改返回类型不叫重载（编译错误）。

### 5.5 递归函数

函数内部调用自身。必须包含**终止条件**，否则会无限递归导致栈溢出。

```csharp
// 阶乘递归
int Factorial(int n)
{
    if (n <= 1)
        return 1;                   // 终止条件
    return n * Factorial(n - 1);     // 递归调用
}
Console.WriteLine(Factorial(5));     // 120

// 斐波那契递归
int Fib(int n)
{
    if (n <= 1) return n;
    return Fib(n - 1) + Fib(n - 2);
}
```

### 5.6 拓展方法

在不修改原类型代码的情况下，为已有类型"添加"新方法。**必须定义在静态类中**，第一个参数用 `this` 指定要拓展的类型。

```csharp
static class Tools
{
    // 为 int 类型拓展方法
    public static void SpeakValue(this int value)
    {
        Console.WriteLine("int的值是：" + value);
    }

    // 为 string 类型拓展方法
    public static void PrintInfo(this string str, string info)
    {
        Console.WriteLine("字符串：" + str + "，信息：" + info);
    }

    // 为自定义类型拓展方法
    public static void CustomMethod(this Test t)
    {
        Console.WriteLine("为Test拓展的方法");
    }
}

// 调用方式 — 就像实例方法一样
int i = 10;
i.SpeakValue();                     // int的值是：10

string s = "hello";
s.PrintInfo("world");              // 字符串：hello，信息：world
```

---

## 六、命名空间

命名空间用于组织和管理代码，避免类名冲突。类似文件系统中的文件夹。

### 6.1 基本使用

```csharp
// 声明命名空间
namespace MyGame
{
    class GameObject { }
    class Player : GameObject { }
}

// 使用 using 引用命名空间
using MyGame;

// 现在可以直接使用 MyGame 下的类
GameObject g = new GameObject();
Player p = new Player();
```

### 6.2 同名类的处理

- 同一命名空间不能有同名类
- 不同命名空间可以有同名类
- 如果多个引用的命名空间中有同名类，必须用全限定名指定

```csharp
namespace MyGame
{
    class GameObject { }
}

namespace MyGame2
{
    class GameObject { }  // 不同命名空间，同名 OK
}

// 使用 using 引用后，如果存在歧义，需指明出处：
using MyGame;
using MyGame2;

// GameObject g = new GameObject();     // 编译错误：歧义
MyGame.GameObject g1 = new MyGame.GameObject();   // 明确指定
MyGame2.GameObject g2 = new MyGame2.GameObject();
```

### 6.3 嵌套命名空间

命名空间可以包含子命名空间，用 `.` 分隔访问。

```csharp
namespace MyGame
{
    namespace UI
    {
        class Image { }
    }

    namespace Game
    {
        class Image { }   // 与 UI.Image 不冲突
    }
}

// 引用嵌套命名空间
using MyGame.UI;
using MyGame.Game;

Image uiImage = new Image();      // 来自 MyGame.UI
Image gameImage = new Image();    // 歧义！需用全限定名
MyGame.Game.Image img = new MyGame.Game.Image();
```

### 6.4 命名空间中类的访问修饰符

| 可用修饰符 | 不可用修饰符 |
|-----------|-------------|
| `public` | `protected` |
| `internal`（默认） | `private` |
| `abstract` | `protected internal` |
| `sealed` | `private protected` |
| `partial` | |

> 命名空间下的类默认是 `internal`，只能在同一个程序集内访问。

---

## 七、面向对象编程

### 7.1 类与对象、成员变量、访问修饰符

**概念：**

类是对象的模板（图纸），通过 `new` 创建实例（对象）。成员变量（字段）存储在类的实例中。

```csharp
// 类的定义：类是对象的模板
class Student
{
    public string name;    // 成员变量（字段）
    public int age;
    public bool sex;

    // 成员方法
    public void SayHello()
    {
        Console.WriteLine("大家好，我叫" + name);
    }
}

// 创建对象（实例化）
Student s1 = new Student();
Student s2 = new Student();

// 给成员变量赋值
s1.name = "张三";
s1.age = 18;

// 调用成员方法
s1.SayHello();    // 大家好，我叫张三
```

**默认值**：数值类型默认 `0`，`bool` 默认 `false`，引用类型默认 `null`。

**对象是引用类型：**

```csharp
// 对象变量存的是引用，赋值是共享同一对象
Student s3 = s1;
s3.age = 99;
Console.WriteLine(s1.age);   // 99（s1 和 s3 指向同一对象）
```

**访问修饰符：**

| 访问修饰符 | 含义 |
|-----------|------|
| `public` | 任意位置可访问 |
| `private` | 仅类内部可访问（默认） |
| `protected` | 类内部和子类可访问 |
| `internal` | 同一程序集内可访问 |

```csharp
class Person
{
    public string name = "李四";     // 初始化的成员
    public int age;                  // 默认值 0
    public E_SexType sex;            // 默认值 第一个枚举值
    public Person girlfriend;        // 默认值 null
    public Person[] friends;         // 默认值 null
}
```

### 7.2 构造函数与析构函数

构造函数在 `new` 创建对象时自动调用，用于初始化对象。构造函数名与类名相同，无返回类型。

```csharp
class Person
{
    public string name;
    public int age;

    // 无参构造函数
    public Person()
    {
        name = "李四";
        age = 18;
    }

    // 有参构造函数
    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }

    // 构造函数链 — 用 this() 调用自身其他构造函数
    public Person(string name, int age, string city) : this(name, age)
    {
        Console.WriteLine("城市：" + city);
    }
}
```

> **重要**：如果自定义了有参构造函数，则默认无参构造函数会被取消，除非手动再定义。

C# 有垃圾回收（GC），不需要手动释放内存。当对象不再被引用时，GC 会自动回收。

```csharp
Person p = new Person();
p = null;   // 原对象成为垃圾，等待 GC 回收
```

### 7.3 成员属性

属性是字段的封装，通过 `get`/`set` 访问器控制读写，可以在访问时添加验证或处理逻辑。

```csharp
class Person
{
    private int money;   // 私有字段

    public int Money
    {
        get
        {
            // 读取时解密
            return (money - 5) / 8;
        }
        set
        {
            // 写入时加密并验证
            if (value < 0)
            {
                value = 0;
                Console.WriteLine("金额不能为负，已设为0");
            }
            money = value * 8 + 5;
        }
    }
}
```

**自动属性**（无额外逻辑时）：

```csharp
public string Name { get; set; }              // 可读可写
public int Age { get; private set; }           // 外部只读
public float Height { get; private set; }      // 外部只读
```

### 7.4 静态成员与静态类

`static` 成员属于类本身，不属于任何实例。通过 `类名.成员` 访问。

```csharp
class MathHelper
{
    public const float G = 9.8f;           // const 编译时常量
    public static float PI = 3.14159f;      // static 字段

    // 静态方法只能访问静态成员
    public static float CalcCircleArea(float r)
    {
        return PI * r * r;
    }
}

// 调用（无需实例化）
float area = MathHelper.CalcCircleArea(5);
Console.WriteLine(MathHelper.PI);
```

**静态类**：用 `static class` 声明，不能实例化，所有成员必须是静态的。

```csharp
static class StaticClass
{
    public static int testInt = 100;

    static StaticClass()  // 静态构造函数：仅调用一次，在首次使用前自动执行
    {
        Console.WriteLine("静态类初始化");
    }
}
```

> 普通类也可以有静态构造函数：在首次实例化或访问静态成员时自动调用一次。

### 7.5 索引器

让对象能像数组一样用 `[]` 语法访问数据。

```csharp
class Person
{
    private string name;
    private int age;
    private Person[] friends;
    private int[,] array;

    // 按 int 索引，访问 friends 数组
    public Person this[int index]
    {
        get { return friends[index]; }
        set { friends[index] = value; }
    }

    // 二维索引器
    public int this[int i, int j]
    {
        get { return array[i, j]; }
        set { array[i, j] = value; }
    }

    // 按 string 索引，访问指定字段
    public string this[string fieldName]
    {
        get
        {
            switch (fieldName)
            {
                case "name": return name;
                case "age": return age.ToString();
                default: return "";
            }
        }
    }
}

// 使用
Person p = new Person();
p[0] = new Person();         // 调用 int 索引器 set
Console.WriteLine(p[0]);     // 调用 int 索引器 get
Console.WriteLine(p["name"]); // 调用 string 索引器 get
```

### 7.6 继承基本规则

C# 只支持**单继承**（一个类只能继承一个父类），但可以**多层继承**。子类获得父类所有 `public` 和 `protected` 成员。

```csharp
class Teacher
{
    public string name;
    public int number;

    public void SpeakName()
    {
        Console.WriteLine(name);
    }
}

// TeachingTeacher 继承 Teacher
class TeachingTeacher : Teacher
{
    public string subject;

    public void SpeakSubject()
    {
        Console.WriteLine("我是{0}老师", subject);
    }
}

// RapTeacher 继承 TeachingTeacher，形成三级继承链
class RapTeacher : TeachingTeacher
{
    public void Skill()
    {
        Console.WriteLine("{0}老师教你科目：{1}", name, subject);
        // 可以访问祖父类 Teacher 的 name 字段
    }
}
```

### 7.7 继承中的构造函数

创建子类对象时，构造函数从顶层父类开始逐级向下执行。如果父类没有无参构造函数，子类必须用 `base()` 显式调用父类构造函数。

```csharp
class GameObject
{
    public GameObject() { Console.WriteLine("GameObject构造"); }
}

class Player : GameObject
{
    public Player() { Console.WriteLine("Player构造"); }
}

class MainPlayer : Player
{
    public MainPlayer() { Console.WriteLine("MainPlayer构造"); }
}

// new MainPlayer() 输出：
// GameObject构造
// Player构造
// MainPlayer构造
```

**base() 调用父类指定构造函数：**

```csharp
class Father
{
    public Father(int i)
    {
        Console.WriteLine("父类构造函数：" + i);
    }
}

class Son : Father
{
    public Son(int i) : base(i)   // 必须调用 base，因为 Father 没有无参构造
    {
        Console.WriteLine("子类构造函数");
    }
}
```

### 7.8 密封类

`sealed` 修饰的类**不能被继承**。

```csharp
sealed class Father { }

// class Son : Father { }   // 编译错误：无法继承密封类
```

### 7.9 抽象类与抽象方法

`abstract` 类不能实例化，只能被继承。抽象方法没有方法体，子类必须用 `override` 实现。

```csharp
abstract class Fruits
{
    public string name;

    public abstract void Bad();   // 抽象方法：无实现体
}

class Apple : Fruits
{
    public override void Bad()    // 必须 override 实现
    {
        Console.WriteLine("苹果坏了");
    }
}

// Fruits f = new Fruits();   // 错误：抽象类不能实例化
Fruits f = new Apple();      // 正确：通过父类引用子类对象
```

**抽象方法规则：**

- 只能在抽象类中声明
- 不能是 `private`
- 没有方法体（只有声明）

### 7.10 多态

多态允许父类引用调用子类重写的方法，运行时决定具体调用哪个版本。

**virtual + override（真正的多态）：**

```csharp
class GameObject
{
    public virtual void Atk()
    {
        Console.WriteLine("游戏对象攻击");
    }
}

class Player : GameObject
{
    public override void Atk()
    {
        base.Atk();                    // 调用父类版本
        Console.WriteLine("玩家的攻击");
    }
}

// 多态行为
GameObject p = new Player("李四");
p.Atk();  // 输出：游戏对象攻击  +  玩家的攻击
          // 运行时调用的是 Player 的版本
```

**new 方法隐藏（不是多态）：**

```csharp
class Son : Father
{
    public new void SpeakName()
    {
        Console.WriteLine("Son的方法");
    }
}

Father f = new Son();
f.SpeakName();            // 输出："Father的方法"（父类引用调父类方法）
(f as Son).SpeakName();   // 输出："Son的方法"（必须转成子类才调子类方法）
```

> `new` 只是隐藏，不是覆盖。父类引用仍然调用父类方法。只有 `virtual + override` 才是真正的运行时多态。

### 7.11 接口

接口声明了一组功能契约，实现接口的类必须实现其中所有成员。接口不能有成员变量和方法实现。

```csharp
interface IFly
{
    void Fly();
    string Name { get; set; }       // 属性声明
    int this[int index] { get; set; } // 索引器声明
}
```

**接口规则：**

- 不能包含成员变量（字段）
- 只能有方法、属性、索引器、事件的声明
- 成员不能有实现体
- 所有成员隐式为 `public`
- 接口可以继承其他接口（但不能继承类）
- 类可以同时实现多个接口

```csharp
class Person : Animal, IFly    // 继承类 + 实现接口
{
    public void Fly() { }
    public string Name { get; set; }
    public int this[int index]
    {
        get { return 0; }
        set { }
    }
}
```

**接口继承接口：**

```csharp
interface IMove : IFly, IWalk   // 接口可多继承
{
    void Run();
}
```

**显式接口实现**（解决命名冲突）：

```csharp
class Player : IAtk, ISuperAtk
{
    void IAtk.Atk()            // 显式实现，不能加 public
    {
        Console.WriteLine("普通攻击");
    }
    void ISuperAtk.Atk()
    {
        Console.WriteLine("大招攻击");
    }
}

Player p = new Player();
(p as IAtk).Atk();        // "普通攻击"
(p as ISuperAtk).Atk();   // "大招攻击"
```

> 显式实现用于两个接口有同名方法时区分调用。调用时必须转换为对应接口类型。

### 7.12 抽象类与接口的区别

| | 抽象类（`abstract class`） | 接口（`interface`） |
|---|------|------|
| **关键字** | `abstract class` | `interface` |
| **继承** | 单继承（一个类只能继承一个抽象类） | 多实现（一个类可实现多个接口） |
| **成员** | 可以有字段、属性、方法、构造函数等 | 只能有方法/属性/索引器/事件的声明 |
| **方法实现** | 可以有已实现的方法和抽象方法 | 所有方法都没有实现（仅声明） |
| **访问修饰符** | 成员可以有任意访问修饰符 | 成员隐式为 `public` |
| **构造函数** | 可以有 | 不能有 |
| **实例化** | 不能直接实例化 | 不能直接实例化 |
| **适用场景** | "是什么" — 有共同基类的继承关系 | "能做什么" — 跨类的能力契约 |

```csharp
// 抽象类：定义"是什么"
abstract class Animal
{
    public string Name;
    public abstract void Speak();    // 子类必须实现
    public void Sleep()              // 可以包含已实现的方法
    {
        Console.WriteLine(Name + "在睡觉");
    }
}

// 接口：定义"能做什么"
interface IFly
{
    void Fly();
}
interface ISwim
{
    void Swim();
}

// 类可以继承一个抽象类 + 实现多个接口
class Duck : Animal, IFly, ISwim
{
    public override void Speak() { Console.WriteLine("嘎嘎"); }
    public void Fly() { Console.WriteLine("鸭子飞"); }
    public void Swim() { Console.WriteLine("鸭子游"); }
}
```

> 选择原则：当多个类共享代码和字段 → 抽象类；当多个不相关的类需要相同行为 → 接口。

### 7.13 内部类与分部类

**内部类（嵌套类）**：类定义在另一个类的内部。用 `OuterClass.InnerClass` 访问。

```csharp
class Person
{
    public class Body
    {
        class Arm { }    // 甚至可多层嵌套
    }
}

Person.Body body = new Person.Body();
```

**分部类（partial）**：同一个类拆分到多个文件中声明，编译时自动合并。

```csharp
partial class Student
{
    public bool sex;
    public string name;

    partial void Speak();       // 分部方法：只声明
}

partial class Student
{
    public int number;

    partial void Speak()        // 分部方法：实现
    {
        Console.WriteLine("Student的方法");
    }
}
```

### 7.14 密封方法

`sealed override` 阻止子类进一步重写已被 `override` 的方法。

```csharp
class Person : Animal
{
    public override void Eat()
    {
        Console.WriteLine("人吃饭");
    }

    public override void Speak()
    {
        Console.WriteLine("人说话");
    }
}

class WhitePerson : Person
{
    public sealed override void Eat()
    {
        base.Eat();    // 调用 Person.Eat
    }
    public sealed override void Speak()
    {
        base.Speak();  // 调用 Person.Speak
    }
}
// WhitePerson 的子类无法再 override Eat 和 Speak
```
### 7.15 万物之父与装箱拆箱

`object` 是所有类型的基类（C# 中一切皆派生自 `object`）。

```csharp
// object 可以引用任何类型
object o1 = 3;
object o2 = "hello";
object o3 = new Person();
```

**装箱**：值类型 → `object`（数据从栈移到堆）  
**拆箱**：`object` → 值类型（数据从堆移到栈）

```csharp
// 装箱
int a = 42;
object obj = a;        // 装箱：值类型包装成 object

// 拆箱
int b = (int)obj;      // 拆箱：object 还原为 int
```

> 装箱拆箱有性能开销，应避免在热路径中频繁使用。

**类型检查与安全转换：**

```csharp
object o = new Son();

// is：判断是否为某类型
if (o is Son)
{
    (o as Son).Speak();  // as：安全转换（失败返回 null，不抛异常）
}
```

### 7.16 万物之父中的方法

`object` 类提供了三类方法：静态方法、成员方法、虚方法。

**静态方法：**

| 方法 | 说明 |
|------|------|
| `Object.Equals(a, b)` | 判断两个对象是否相等（值类型比值，引用类型比引用地址） |
| `Object.ReferenceEquals(a, b)` | 判断两个对象是否为同一引用（值类型始终返回 `false`） |

```csharp
// Equals — 静态版本
Console.WriteLine(Object.Equals(1, 1));          // True（值类型比值）

Test t = new Test();
Test t2 = t;
Console.WriteLine(Object.Equals(t, t2));          // True（同一引用）

// ReferenceEquals — 只比较引用
Console.WriteLine(Object.ReferenceEquals(t, t2));  // True（同一引用）
Console.WriteLine(Object.ReferenceEquals(1, 1));   // False（值类型装箱后地址不同）
```

**成员方法：**

| 方法 | 说明 |
|------|------|
| `GetType()` | 获取对象的运行时 `Type` 对象，用于反射 |
| `MemberwiseClone()` | 创建**浅拷贝**：值类型字段独立复制，引用类型字段仍指向原对象 |

> `MemberwiseClone()` 是 `protected` 方法，只能在类内部通过自定义方法调用。

```csharp
class Test
{
    public int i = 1;
    public Test2 t2 = new Test2();

    public Test Clone()
    {
        return MemberwiseClone() as Test;  // 浅拷贝
    }
}

class Test2 { public int i = 2; }

// 使用
Test T = new Test();
Test T2 = T.Clone();         // 浅拷贝

// 修改克隆体
T2.i = 20;                   // 值类型：独立副本，T.i 不受影响
T2.t2.i = 21;                // 引用类型：共享对象，T.t2.i 也变为 21！

Console.WriteLine(T.t2.i);   // 21 ← 被 T2 的修改影响
```

> **浅拷贝 vs 深拷贝**：浅拷贝只复制对象本身，引用成员仍指向同一对象；深拷贝会递归复制整个对象图。

**虚方法（可 override）：**

| 方法 | 说明 |
|------|------|
| `Equals(object)` | 实例版比较，可重写实现自定义相等逻辑 |
| `GetHashCode()` | 获取哈希码，用于 `Dictionary`、`HashSet` 等哈希集合 |
| `ToString()` | 返回对象的字符串表示，默认返回类型全名 |

```csharp
class Test
{
    public override string ToString()
    {
        return "原神牛逼";    // 自定义字符串表示
    }
}

Test t = new Test();
Console.WriteLine(t);          // 输出：原神牛逼（隐式调用 ToString()）
```

---

## 八、设计原则

### 8.1 里氏替换原则（LSP）

核心思想：**父类容器可以装子类对象**，子类可以替换父类出现的位置，且程序行为不变。

**为什么需要 LSP：**

LSP 是**多态的前提**。多态允许"父类引用调用子类方法"，但要保证替换后程序行为一致，子类不能破坏父类定义的规则。如果子类随意改变行为语义，父类容器调用时就会出现意外结果。

```csharp
// 正例：父类容器装子类对象
GameObject player = new Player();
GameObject monster = new Monster();
GameObject boss = new Boss();

// 多态数组
GameObject[] objects = new GameObject[]
{
    new Player(),
    new Monster(),
    new Boss()
};

// 使用 is 类型检查 + as 安全转换
if (player is Player)
{
    (player as Player).PlayerAtk();   // 调用子类特有方法
}
```

**反例（违反 LSP）：**

子类重写时**破坏父类约定的行为语义**，父类容器调用时抛异常/结果错误。

```csharp
class GameObject
{
    public virtual void Move()
    {
        Console.WriteLine("物体移动");
    }
}

// 违反 LSP：Wall 不是"会移动的物体"，却强行继承 Move
class Wall : GameObject
{
    public override void Move()
    {
        throw new Exception("墙不能移动！");   // 破坏了父类的行为约定
    }
}

// 父类容器统一调用 —— Wall 抛异常，程序崩溃
GameObject[] objects = { new Player(), new Wall() };
foreach (GameObject obj in objects)
{
    obj.Move();   // Player 正常，Wall 抛异常 → 违反 LSP
}
```

> **如何避免**：子类只能扩展（加新行为），不能破坏父类的行为语义。Wall 不应该继承 GameObject 的 Move——把 Move 抽到子类各自的接口/抽象类里，而不是让"不能动的物体"硬实现 Move。


---

## 九、高级特性

### 9.1 运算符重载

通过 `operator` 关键字为自定义类型定义运算符行为。必须是 `public static` 方法。

```csharp
class Point
{
    public int X;
    public int Y;

    // Point + Point
    public static Point operator +(Point p1, Point p2)
    {
        return new Point { X = p1.X + p2.X, Y = p1.Y + p2.Y };
    }

    // Point + int
    public static Point operator +(Point p1, int value)
    {
        return new Point { X = p1.X + value, Y = p1.Y + value };
    }
}

// 使用
Point p1 = new Point { X = 1, Y = 2 };
Point p2 = new Point { X = 3, Y = 4 };
Point p3 = p1 + p2;     // X=4, Y=6
Point p4 = p1 + 5;      // X=6, Y=7
```

### 9.2 委托（delegate）

**概念：**

委托是**函数的容器**，本质是一个类（`delegate` 关键字声明）。它定义了一种"函数规则"（参数和返回值），用来装载符合规则的方法，实现**把函数当参数传递**。

```csharp
// 声明委托：定义规则（这里只是规则，还没有装载函数）
delegate void MyFun();              // 装载无参无返回值函数
delegate int MyFun2(int a);         // 装载返回int、有一个int参数函数

// 委托支持泛型：返回值和参数可变
delegate T MyFun3<T, K>(T t, K k);
```

**声明规则：**

- 可以声明在 `namespace` 或 `class` 中，更多声明在 `namespace` 中
- 访问修饰符默认 `public`
- 同一语句块中不能声明重名委托

**实例化与调用：**

```csharp
static void Fun() { Console.WriteLine("张三做什么"); }
static int Fun2(int value) { return value; }

// 方式1：new 委托名(函数名)
MyFun f = new MyFun(Fun);
f.Invoke();              // 张三做什么

// 方式2：直接赋值（语法糖）
MyFun f2 = Fun;
f2();                    // 直接调用

// 带参数和返回值的委托
MyFun2 f3 = Fun2;
Console.WriteLine(f3(1));   // 1
```

**委托的两种用法：**

```csharp
class Test
{
    // 1. 作为类的成员
    public MyFun fun;
    public MyFun2 fun2;

    // 2. 作为函数的参数 —— 先处理自己的逻辑，再执行传入的函数
    public void TestFun(MyFun fun, MyFun2 fun2)
    {
        int i = 1;
        i *= 2;
        i += 2;
        this.fun = fun;    // 存起来
        this.fun2 = fun2;
    }

    // 增加 / 移除委托（多播）
    public void AddFun(MyFun fun, MyFun2 fun2)
    {
        this.fun += fun;
        this.fun2 = fun2;
    }
    public void RemoveFun(MyFun fun, MyFun2 fun2)
    {
        this.fun -= fun;
        this.fun2 -= fun2;
    }
}
```

**多播委托（+= 装多个函数）：**

```csharp
static void Fun()  { Console.WriteLine("张三做什么"); }
static void Fun3() { Console.WriteLine("李四做什么"); }

MyFun ff = Fun;

ff += Fun3;      // 增：装入第二个函数
ff();            // 依次输出：张三做什么 / 李四做什么

ff -= Fun;       // 减：移除一个函数
ff -= Fun;       // 多减不会报错（无非就是没有可减的）
ff();            // 只输出：李四做什么

ff = null;       // 清空所有
// ff();         // 清空后调用会报错（null 引用）
if (ff != null)  // 调用前先判空
{
    ff();
}
```

**系统内置委托（Action / Func）：**

不用自己声明，直接用 .NET 自带的委托（需 `using System;`）：

| 委托 | 说明 |
|------|------|
| `Action` | 无参无返回值 |
| `Action<T1, T2, ...>` | 可传 n 个参数，无返回值 |
| `Func<TResult>` | 无参有返回值 |
| `Func<T1, T2, ..., TResult>` | 可传 n 个参数，有返回值（最后一个泛型是返回值） |

```csharp
Action action = Fun;              // 无参无返回值
action += Fun3;
action();                          // 张三做什么 / 李四做什么

Action<int, string> action2 = Fun6;   // 两个参数，无返回值

Func<string> funcString = Fun4;   // 无参，返回 string
Func<int> funcInt = Fun5;         // 无参，返回 int
Func<int, int> funInt2 = Fun2;    // 一个 int 参数，返回 int
```

> **适用场景**：委托常用于回调（把"做完事后要执行的方法"传给函数）、事件、以及解耦（调用方不需要知道具体方法是谁）。日常开发优先用系统委托 `Action` / `Func`，不必自己声明。

### 9.3 匿名函数

**概念：**

不需要命名的方法，直接用 `delegate` 关键字定义函数体，赋给委托。适合一次性使用的简单逻辑。

```csharp
// 1. 无参无返回值
Action a = delegate ()
{
    Console.WriteLine("匿名函数逻辑");
};
a();

// 2. 有参数
Action<int, string> b = delegate (int i, string str)
{
    Console.WriteLine(i);
    Console.WriteLine(str);
};
b(10, "Hello, World!");

// 3. 有返回值
Func<int, int, int> c = delegate (int x, int y)
{
    return x + y;
};
int result = c(5, 10);   // 15
```

**作为函数参数或返回值：**

```csharp
class Test
{
    public Action action;

    // 作为参数：处理完自己的逻辑后调用传入的函数
    public void Dosomething(int a, Action fun)
    {
        Console.WriteLine(a);
        fun();
    }

    // 作为返回值
    public Action GetFun()
    {
        return delegate ()
        {
            Console.WriteLine("返回的匿名函数");
        };
    }
}

Test t = new Test();
t.Dosomething(100, delegate () { Console.WriteLine("随参数传入的匿名函数"); });

Action ac = t.GetFun();
ac();
```

**注意：匿名函数没有名字，无法单独移除：**

```csharp
Action ac2 = delegate () { Console.WriteLine("匿名函数1"); };
ac2 += delegate () { Console.WriteLine("匿名函数2"); };
ac2();          // 输出 1 和 2

// ac2 -= delegate() {...};  // 无法移除某个具体的匿名函数（没有引用）
```

### 9.4 lambda 表达式

**概念：**

匿名函数的简写形式，用 `=>`（读作"goes to"）连接参数和函数体。语法：`(参数) => { 函数体 }`。lambda 本质上还是匿名函数，只是写法更简洁。

**三种形态：**

```csharp
// 1. 无参无返回：() => 语句 或 () => { 语句块 }
Action a_lambda = () => { Console.WriteLine("匿名函数逻辑"); };

// 2. 有参：参数类型可以省略（Action/Func 已指明类型）
Action<int, string> b_lambda = (i, str) =>
{
    Console.WriteLine(i);
    Console.WriteLine(str);
};

// 3. 有返回值：单行表达式直接写，省略 return、分号、大括号
Func<int, int, int> c_lambda = (x, y) => x + y;   // 等价于 delegate(int x,int y){return x+y;}
```

**匿名函数 vs lambda 对照：**

```csharp
// 匿名函数写法
Action a1 = delegate () { Console.WriteLine("逻辑"); };
Func<int, int, int> f1 = delegate (int x, int y) { return x + y; };

// 同样功能的 lambda（更简洁）
Action a2 = () => Console.WriteLine("逻辑");
Func<int, int, int> f2 = (x, y) => x + y;
```

**作为参数传入：**

```csharp
t.Dosomething(100, () => Console.WriteLine("随参数传入的Lambda"));
```

**注意：lambda 也无法单独移除（每次写都是新对象）：**

```csharp
Action ac2 = () => Console.WriteLine("1");
ac2 += () => Console.WriteLine("2");

ac2 -= () => Console.WriteLine("1");   // 无效！又创建了一个新对象，不是原来那个
ac2();    // 依然输出 1 和 2
```

> lambda 是日常开发中最常用的委托写法，重点掌握 `(参数) => 表达式/语句块` 的简写形式。

### 9.5 事件（event）

**概念：**

事件是**委托的封装**（事件是委托的一个实例）。声明语法：`访问修饰符 event 委托类型 委托变量名`。

```csharp
class Test
{
    // 委托成员变量：用于存储函数
    public Action myFun;

    // 事件成员变量：用于存储函数
    public event Action myEvent;

    public Test()
    {
        // 委托和事件在类的内部用法完全一样
        myFun = TestFun;
        myFun += TestFun;
        myFun -= TestFun;
        myFun();          // 直接调用
        myFun = null;     // 清空

        myEvent = TestFun;
        myEvent += TestFun;
        myEvent -= TestFun;
        myEvent();        // 直接调用
        myEvent = null;   // 清空
    }

    public void TestFun() { Console.WriteLine("TestFun"); }

    // 在类的内部封装事件的调用
    public void DoEvent()
    {
        if (myEvent != null)
        {
            myEvent();
        }
    }
}
```

**事件与委托的区别（核心）：**

| | 委托字段（`public Action`） | 事件（`public event Action`） |
|---|------|------|
| **类外直接赋值** | 可以 `t.myFun = null` | 编译报错，不能赋值 |
| **类外增减** | 可以 `+=` / `-=` | 可以 `+=` / `-=` |
| **类外直接调用** | 可以 `t.myFun()` | 编译报错，只能类内部调用 |

```csharp
Test t = new Test();

// 委托：类外可以直接赋值、增减、调用
t.myFun = null;
t.myFun = TestFun;
t.myFun += TestFun;
t.myFun -= TestFun;
t.myFun();              // OK

// 事件：
// t.myEvent = null;    // 编译错误：不能直接赋值
t.myEvent += TestFun;   // OK：可以增减
t.myEvent -= TestFun;   // OK：可以增减
// t.myEvent();         // 编译错误：不能直接调用（只能在类内部调用）
t.DoEvent();            // 通过类的方法触发事件
```

> **为什么要用事件**：委托字段完全公开，外部可以随意 `= null` 清空或直接调用，不安全；事件只允许外部 `+=`/`-=`（注册/注销），不允许赋值和直接触发，防止外部破坏。事件的触发权保留在类内部（通过公开方法触发），体现了封装思想。

### 9.6 预处理指令

**概念：**

预处理指令是**以 `#` 开头**的指令，在**编译期**（而非运行时）生效，用于控制哪些代码参与编译。`#region` 折叠代码块也是预处理指令。

**1. `#define` / `#undef`（定义 / 取消符号）**

```csharp
#define Unity4
#define Unity5
#define Unity2017
#define Unity2019
#undef Unity4            // 取消定义（必须在所有代码之前）

#define IOS
```

> `#define` / `#undef` 必须写在**文件最开头**（所有 `using` 之前），作用范围是整个文件。

**2. `#if` / `#elif` / `#else` / `#endif`（条件编译）**

和 `if / else if / else` 类似，但作用于编译期，可用来**判断当前编译环境**（平台、版本）。支持逻辑或 `||` 和逻辑与 `&&`。

```csharp
#if Unity4
    Console.WriteLine("版本为Unity4");
#elif Unity2017 || Unity2019        // 逻辑或：满足任一即可
    Console.WriteLine("版本为Unity2017或Unity2019");
#else
    Console.WriteLine("其他版本");
#endif
```

**3. `#warning` / `#error`（编译警告 / 错误）**

```csharp
#warning 这个版本不合法      // 编译时输出警告（仍能编译通过）
#error 这个版本不合法        // 编译时直接报错（编译失败）
```

**4. `#region` / `#endregion`（折叠代码块）**

```csharp
#region 折叠区域说明
// 这里一大段代码可以在 IDE 中折叠起来
#endregion
```

**指令汇总：**

| 指令 | 作用 |
|------|------|
| `#define 符号` | 定义符号 |
| `#undef 符号` | 取消符号定义 |
| `#if` / `#elif` / `#else` / `#endif` | 条件编译（按符号决定编译哪段代码） |
| `#warning` | 编译期警告 |
| `#error` | 编译期错误 |
| `#region` / `#endregion` | 折叠代码块（仅 IDE 显示用） |

> **典型用途**：同一份代码在多个平台/版本上编译时，用条件编译屏蔽不兼容的代码（例如 Unity 不同版本 API 差异、iOS/Android 平台差异代码）。

---

## 十、泛型

泛型是**类型参数化**的机制：在定义类/方法/接口时先用占位符 `T` 表示类型，使用时再指定具体类型。好处是**类型安全**（编译期检查）+ **代码复用**（一份代码适配多种类型）。

### 10.1 泛型类

```csharp
class TestClass<T>
{
    public T value;
}

// 使用 —— 实例化时指定具体类型
TestClass<int> t = new TestClass<int>();
t.value = 1;

TestClass<string> t2 = new TestClass<string>();
t2.value = "Hello";
```

**多个类型参数**：

```csharp
class TestClass2<T1, T2, Z, M, JJ, KK>
{
    public T1 value1;
    public T2 value2;
    public Z value3;
    // ...
}

TestClass2<int, string, double, float, TestClass<int>, short> t3 =
    new TestClass2<int, string, double, float, TestClass<int>, short>();
```

### 10.2 泛型接口

```csharp
interface ITestInterface<T>
{
    T Value { get; set; }
}

// 实现时指定具体类型
class Test : ITestInterface<int>
{
    public int Value { get; set; }
}
```

### 10.3 泛型方法

**普通类中的泛型方法**：方法自己带类型参数。

```csharp
class Test2
{
    public void TestFun<T>(T value)
    {
        Console.WriteLine(value);
    }

    public T TestFun<T>(string v)      // 泛型返回值
    {
        return default(T);             // default(T)：T 的默认值
    }

    public void TestFun<T1, T2>(T1 v1, T2 v2)  // 多个类型参数
    { }
}
```

**泛型类中的泛型方法**：

> 注意：`Test2` 和 `Test2<T>` 是两个不同的类（C# 允许泛型与非泛型同名共存，因为类型参数数量不同）。上面演示普通类中的泛型方法，这里演示泛型类中的方法。

```csharp
class Test2<T>
{
    public T value;

    // 这不是泛型方法，是泛型类中的普通方法
    // T 在实例化类时已确定，调用时不能再指定
    public void TestFun(T t) { }

    // 这才是泛型方法 —— K 由方法调用时指定
    public void TestFun<K>(K k) { }
}

Test2<int> tt = new Test2<int>();
tt.TestFun(1);                  // 用类的 T = int
tt.TestFun<string>("123");      // 方法自己的 K = string
```

### 10.4 泛型的作用

解决了非泛型集合（如 ArrayList）的两个问题：**类型不安全**（什么都能塞）和**装箱拆箱开销**。用泛型手写一个类型安全的动态数组：

```csharp
class MyArrayList<T>
{
    private T[] array;
    private int count;

    public MyArrayList()
    {
        array = new T[10];
        count = 0;
    }

    public void Add(T item)
    {
        if (count >= array.Length)
            Array.Resize(ref array, array.Length * 2);  // 自动扩容
        array[count++] = item;
    }

    public T Get(int index)
    {
        if (index < 0 || index >= count)
            throw new IndexOutOfRangeException();
        return array[index];
    }

    public int Count { get { return count; } }
}
```

> 这就是 `List<T>` 的实现思路。泛型让集合在**编译期**就确定元素类型，存取不再需要拆箱，也比 ArrayList 更快。

### 10.5 泛型约束

泛型约束用 `where` 关键字**限制类型参数 T 的取值**，让泛型代码能安全地使用特定类型才有的功能。

**约束种类：**

| 约束写法 | 含义 |
|----------|------|
| `where T : struct` | T 必须是**值类型**（int、float、bool、struct 等） |
| `where T : class` | T 必须是**引用类型**（string、class、数组等） |
| `where T : new()` | T 必须有无参构造函数（可 `new T()`） |
| `where T : <基类名>` | T 必须继承自指定基类 |
| `where T : <接口名>` | T 必须实现指定接口 |
| `where T : U` | T 必须是 U 的派生类或实现 U 接口 |

**各约束示例：**

```csharp
// 值类型约束
class ValueBox<T> where T : struct
{
    public T Value;
    public void TestFun<K>(K v) where K : struct { }
}

// 引用类型约束
class ReferenceBox<T> where T : class
{
    public T Value;
    public void TestFun<K>(K v) where K : class { }
}

// 无参构造函数约束 —— 可以安全 new T()
class NewableBox<T> where T : new()
{
    public T Value = new T();
}
```

```csharp
class Animal { }                 // 基类
class Dog
{
    public Dog(int age) { }      // 只有有参构造
}
class Cat : Animal { }           // 继承 Animal

// 基类约束 —— T 必须是 Animal 或其派生类
class AnimalBox<T> where T : Animal
{
    public T Value;
}

AnimalBox<Animal> box1 = new AnimalBox<Animal>();
AnimalBox<Cat> box2 = new AnimalBox<Cat>();      // Cat 继承 Animal，可以
//AnimalBox<Dog> box3 = new AnimalBox<Dog>();    // 不行：Dog 与 Animal 无关
```

```csharp
interface IFly { }
interface IMove : IFly { }       // 接口继承接口
class Bird : IFly { }            // 实现 IFly

// 接口约束 —— T 必须实现 IFly
class FlyBox<T> where T : IFly
{
    public T Value;
}

FlyBox<IFly> box1 = new FlyBox<IFly>();
box1.Value = new Bird();         // Bird 实现了 IFly，可以
FlyBox<IMove> box2 = new FlyBox<IMove>();
```

```csharp
// 另一个泛型参数约束 —— T 必须是 U 的派生类或实现 U 接口
class DerivedBox<T, U> where T : U
{
    public T Value;
}

DerivedBox<IMove, IFly> box = new DerivedBox<IMove, IFly>();
// IMove 继承自 IFly，满足 T : U
```

**约束组合与多参数约束：**

```csharp
// 多个约束组合（用逗号分隔）
class CombinedBox<T> where T : class, new()   // 必须是引用类型 + 有无参构造
{ }

// 多个类型参数各自有约束
class MultiBox<T, K>
    where T : class, new()
    where K : struct
{ }
```

**约束使用场景：**

```csharp
// 错误示范：不约束时不能用 new T()
class UnconstrainedBox<T>
{
    //public T t = new T();  // 编译错误：无法确定 T 有无无参构造
}

// 正确：加上 new() 约束后可以
class ConstrainedBox<T> where T : new()
{
    public T t = new T();    // OK
}
```

> **记忆口诀**：`struct` 管值类型，`class` 管引用类型，`new()` 管能构造，基类/接口管继承关系。约束让泛型代码从"什么都能装"变成"符合条件的才能装"。

### 10.6 协变与逆变

**概念：**

协变和逆变描述**泛型委托之间**的转换关系，用 `out` / `in` 修饰泛型参数实现，是"父子类替换"规则在泛型上的延伸。

| 修饰符 | 名称 | 含义 | 限制 |
|--------|------|------|------|
| `out T` | **协变** | 父类泛型可以装子类泛型 | 只能作为**返回值** |
| `in T` | **逆变** | 子类泛型可以装父类泛型 | 只能作为**参数** |

```csharp
// 用 out 修饰的泛型：只能作为返回值（协变）
delegate T TestOut<out T>();

// 用 in 修饰的泛型：只能作为参数（逆变）
delegate void TestIn<in T>(T t);

class Father { }
class Son : Father { }
```

**协变（父子类替换思路）：**

父类泛型总能被子类泛型替换——`TestOut<Son>` 可以赋给 `TestOut<Father>`。

```csharp
TestOut<Son> os = () =>
{
    return new Son();
};

// 协变：子类泛型 → 父类泛型
TestOut<Father> of = os;
Father f = of();     // 实际调用的是 os 里装的函数（返回 Son，Son is Father）
```

**逆变（父类替换子类）：**

子类泛型总能被父类泛型替换——`TestIn<Father>` 可以赋给 `TestIn<Son>`。

```csharp
TestIn<Father> iF = (value) =>
{
    // 处理 Father
};

// 逆变：父类泛型 → 子类泛型
TestIn<Son> iS = iF;
iS(new Son());       // 实际调用的是 iF 里装的函数（Son 能当 Father 用）
```

> **记忆**：`out` 协变——出口（返回值）方向，子类泛型给父类泛型用；`in` 逆变——入口（参数）方向，父类泛型给子类泛型用。日常开发少手写，但 .NET 自带的 `Func<out TResult>`、`Action<in T>` 就是靠它实现的。

---

## 十一、集合

集合类是存放一组数据的容器。分为**非泛型集合**（`System.Collections`，存 `object`）和**泛型集合**（`System.Collections.Generic`，类型安全）两类。先学非泛型理解概念，再学泛型版本——泛型版本是日常开发首选。

### 11.1 非泛型集合（System.Collections）

#### 11.1.I ArrayList（可变数组）


解决了普通数组**长度固定**的问题：可以动态增删，长度自动变化。

```csharp
using System.Collections;

ArrayList array = new ArrayList();

// 增 —— 可以放任意类型
array.Add(1);
array.Add("123");
array.Add(true);
array.Add(new Test());       // 自定义类也可以

ArrayList array2 = new ArrayList();
array2.Add(123);
array.AddRange(array2);      // 把另一个集合整体追加进来

array.Insert(1, "插入的元素"); // 指定位置插入

// 删
array.Remove(1);             // 从头删除第一个值为1的元素
array.RemoveAt(2);           // 删除指定索引的元素
//array.Clear();             // 清空所有元素

// 查
Console.WriteLine(array[0]);          // 索引访问
array.Contains("123");                // 是否包含某元素 → bool
int index = array.IndexOf(true);      // 正向查找，返回索引；找不到返回 -1
int lastIndex = array.LastIndexOf(true); // 反向查找

// 改
array[0] = "999";            // 索引赋值

// 遍历
for (int i = 0; i < array.Count; i++)   // Count = 元素个数（不是 Length）
    Console.WriteLine(array[i]);

foreach (object item in array)          // 遍历出来都是 object
    Console.WriteLine(item);
```

> 与数组对比：数组用 `Length`，ArrayList 用 `Count`。ArrayList 存的是 `object`，取出使用时可能需要类型转换。

#### 11.1.II Hashtable（哈希表）


以**键值对（key-value）**形式存储，类似字典。**key 唯一，value 可以重复**。

```csharp
using System.Collections;

Hashtable hashtable = new Hashtable();

// 增 —— key 和 value 都可以是任意类型
hashtable.Add(1, "123");
hashtable.Add("123", 2);
hashtable.Add(true, false);

// 删
hashtable.Remove(1);         // 只能通过 key 删除
hashtable.Remove(2);         // 删除不存在的 key 不会报错
hashtable.Clear();           // 清空

// 查 —— 通过 key 取值，找不到返回 null
Console.WriteLine(hashtable[1]);
Console.WriteLine(hashtable[4]);        // null

hashtable.Contains(1);                 // 按 key 判断是否存在
hashtable.ContainsKey(2);              // 等价写法
hashtable.ContainsValue("123");        // 按 value 判断是否存在

// 改 —— 只能改 value，不能改 key
hashtable[1] = 100.5f;

// 遍历
Console.WriteLine(hashtable.Count);    // 键值对个数

// 1. 遍历 key
foreach (object key in hashtable.Keys)
    Console.WriteLine("键:" + key + " 值:" + hashtable[key]);

// 2. 遍历 value
foreach (object value in hashtable.Values)
    Console.WriteLine("值:" + value);

// 3. 遍历键值对（DictionaryEntry 是键值对结构体）
foreach (DictionaryEntry item in hashtable)
    Console.WriteLine("键:" + item.Key + ", 值:" + item.Value);

// 4. 迭代器遍历
IDictionaryEnumerator myEnumerator = hashtable.GetEnumerator();
while (myEnumerator.MoveNext())
    Console.WriteLine("键:" + myEnumerator.Key + ", 值:" + myEnumerator.Value);
```

#### 11.1.III Queue（队列）


**先进先出（FIFO）**。就像排队：先来的先走。只能从队首取、队尾进。

```csharp
using System.Collections;

Queue queue = new Queue();

// 增 —— 入队（队尾）
queue.Enqueue(1);
queue.Enqueue("123");
queue.Enqueue(1.4f);

// 取 —— 出队（队首），取出后元素被移除
object v = queue.Dequeue();
Console.WriteLine(v);        // 1

// 查
v = queue.Peek();            // 只看队首，不移除
queue.Contains("123");       // 是否包含某元素

// 改
// 队列不支持直接修改元素，要先 Dequeue 出来，改完再 Enqueue 回去
queue.Clear();               // 清空

// 遍历
foreach (object item in queue)
    Console.WriteLine(item);

object[] array = queue.ToArray();   // 转成数组

while (queue.Count > 0)             // 边取边删，直到取空
    Console.WriteLine(queue.Dequeue());
```

> 队列只关心两端的操作，中间的元素不能直接访问。

#### 11.1.IV Stack（栈）


**后进先出（LIFO）**。就像叠盘子：最后放的先拿。只能从栈顶存取。

```csharp
using System.Collections;

Stack stack = new Stack();

// 增 —— 入栈（压到栈顶）
stack.Push(1);
stack.Push("123");
stack.Push(true);

// 取 —— 出栈（弹栈顶），取出后元素被移除
object v = stack.Pop();
Console.WriteLine(v);        // true（最后放的先出来）

// 查
v = stack.Peek();            // 只看栈顶，不移除
stack.Contains("123");       // 是否包含某元素

// 改
// 栈中的元素无法直接修改，也没有索引器，不能用 for 循环遍历
stack.Clear();               // 清空

// 遍历
foreach (object item in stack)       // foreach 从栈顶开始
    Console.WriteLine(item);

object[] arr = stack.ToArray();      // 转成数组

while (stack.Count > 0)
    Console.WriteLine(stack.Pop());
```

#### 11.1.V 四者对比


| 集合 | 结构 | 顺序 | 增删位置 | 特点 |
|------|------|------|----------|------|
| `ArrayList` | 动态数组 | 插入顺序 | 任意位置 | 可动态增删、可索引访问 |
| `Hashtable` | 键值对 | 无序 | 按 key | key 唯一，查找快 |
| `Queue` | 队列 | FIFO | 队尾进、队首出 | 先进先出 |
| `Stack` | 栈 | LIFO | 栈顶进出 | 后进先出 |

> 这些是非泛型集合，存取的是 `object`（有装箱/拆箱开销）。泛型版本 `List<T>`、`Dictionary<K,V>`、`Queue<T>`、`Stack<T>` 类型安全且性能更好，是日常开发的首选。

---

### 11.2 泛型集合（System.Collections.Generic）

#### 11.2.I List\<T\> 的增删查改


```csharp
using System.Collections.Generic;

List<int> list = new List<int>();       // 声明时指定元素类型
List<string> list2 = new List<string>();
List<bool> list3 = new List<bool>();
```

**增：**

```csharp
list.Add(1);                    // 末尾追加
list.Add(2);
list.Add(3);

List<string> other = new List<string>();
other.Add("123");
list2.AddRange(other);          // 整体追加另一个集合

list.Insert(0, 999);            // 指定位置插入
```

**删：**

```csharp
list.Remove(1);                 // 按值删除第一个匹配项
list.RemoveAt(0);               // 按索引删除
list.Clear();                   // 清空所有元素
```

**查：**

```csharp
Console.WriteLine(list[0]);     // 索引访问

list.Contains(1);               // 是否包含 → bool

int index = list.IndexOf(2);    // 正向查找，返回索引；找不到返回 -1
int last = list.LastIndexOf(2); // 反向查找
```

**改：**

```csharp
list[0] = 99;                   // 索引赋值
```

**遍历：**

```csharp
Console.WriteLine(list.Count);      // 元素个数
Console.WriteLine(list.Capacity);   // 容量（自动扩容）

for (int i = 0; i < list.Count; i++)    // for 遍历
    Console.WriteLine(list[i]);

foreach (int item in list)              // foreach 遍历
    Console.WriteLine(item);
```

#### 11.2.II List\<T\> 排序

`List<T>` 提供 `Sort()` 方法排序。根据元素类型，有三种排序方式。

**方式1：基本类型直接 Sort（自带比较规则）**

`int`、`string` 等基本类型已实现比较接口，直接调用即可。

```csharp
List<int> list = new List<int>();
list.Add(6);
list.Add(3);
list.Add(4);
list.Add(1);

list.Sort();          // 升序排序 → 1, 3, 4, 6
```

> `ArrayList` 也有 `Sort()` 方法，用法相同。

**方式2：自定义类实现 IComparable\<T\> 接口**

自定义类默认无法比较，让它实现 `IComparable<T>` 接口的 `CompareTo` 方法，定义比较规则。

```csharp
public class Person : IComparable<Person>
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    // 返回值规则：
    // 小于 0 → 放在前面
    // 大于 0 → 放在后面
    // 等于 0 → 位置不变
    public int CompareTo(Person other)
    {
        if (this.Age > other.Age)
            return 1;
        else if (this.Age == other.Age)
            return 0;
        else
            return -1;
    }

    public override string ToString()
    {
        return $"{Name} ({Age}岁)";
    }
}

// 使用
List<Person> people = new List<Person>();
people.Add(new Person("张三", 25));
people.Add(new Person("李四", 30));
people.Add(new Person("王五", 20));

Console.WriteLine("排序前：" + string.Join(", ", people));
people.Sort();      // 按 Age 升序
Console.WriteLine("排序后：" + string.Join(", ", people));
// 输出：王五 (20岁), 张三 (25岁), 李四 (30岁)
```

**方式3：Sort 传委托 / lambda（临时指定比较规则）**

不想改类的定义，或想临时用另一种规则排序时，给 `Sort` 传一个比较函数。

```csharp
class ShopItem
{
    public int id;
    public ShopItem(int id) { this.id = id; }
}

List<ShopItem> shopItems = new List<ShopItem>();
shopItems.Add(new ShopItem(3));
shopItems.Add(new ShopItem(1));
shopItems.Add(new ShopItem(2));

// 用 lambda 传比较规则
shopItems.Sort((s1, s2) => s1.id.CompareTo(s2.id));      // 升序

// 不用 CompareTo，直接三目运算符比较
shopItems.Sort((s1, s2) => { return s1.id > s2.id ? 1 : -1; });
```

**三种方式对比：**

| 方式 | 适用场景 |
|------|----------|
| 直接 `Sort()` | `int`/`string` 等基本类型 |
| 实现 `IComparable<T>` | 自定义类有"默认比较规则"（长期固定） |
| 传委托 / lambda | 临时指定规则，或同一类型需要多种排序方式 |

#### 11.2.III List\<T\> vs ArrayList


| | `List<T>`（泛型） | `ArrayList`（非泛型） |
|---|------|------|
| **类型安全** | 编译期确定，只能存 T 类型 | 存 `object`，什么都能塞 |
| **装箱拆箱** | 无（值类型直接存储） | 有（值类型装箱） |
| **性能** | 快 | 慢（有装箱开销） |
| **取值** | 直接得到 T，无需强转 | 取出是 `object`，需强转 |

```csharp
// ArrayList 的痛点
ArrayList list = new ArrayList();
list.Add(1);                  // 装箱
int a = (int)list[0];         // 取出需强转，还可能类型不一致出错

// List<T> 的改进
List<int> list = new List<int>();
list.Add(1);                  // 直接存 int，无装箱
int a = list[0];              // 直接得到 int，无需强转
```

> 日常开发优先用 `List<T>`。后续的 `Dictionary<K,V>`（键值对）、`Queue<T>`（队列）、`Stack<T>`（栈）也都是对应非泛型版本的泛型替代品。

#### 11.2.IV Dictionary\<K, V\>（泛型键值对）


`Dictionary<K, V>` 是 `Hashtable` 的泛型版本，以**键值对**存储，**key 唯一、value 可重复**。声明时指定 key 和 value 的类型，无需装箱拆箱和强转。

```csharp
Dictionary<int, string> dictionary = new Dictionary<int, string>();
```

**增删查改：**

```csharp
// 增
dictionary.Add(1, "123");
dictionary.Add(2, "222");
dictionary.Add(3, "222");        // value 可以重复

// 删
dictionary.Remove(1);            // 按 key 删除
dictionary.Remove(4);            // 删除不存在的 key 不会报错
dictionary.Clear();              // 清空

// 查 —— 通过 key 取值
Console.WriteLine(dictionary[2]);    // "222"
Console.WriteLine(dictionary[1]);    // "123"

dictionary.ContainsKey(1);           // 按 key 判断是否存在
dictionary.ContainsValue("222");     // 按 value 判断是否存在

// 改 —— 只能改 value，不能改 key
dictionary[3] = "555";
Console.WriteLine(dictionary[3]);    // "555"
```

**遍历（三种方式）：**

```csharp
Console.WriteLine(dictionary.Count);     // 键值对个数

// 1. 遍历 key（通过 key 取 value）
foreach (int item in dictionary.Keys)
    Console.WriteLine(item + ":" + dictionary[item]);

// 2. 遍历 value
foreach (string item in dictionary.Values)
    Console.WriteLine(item);

// 3. 遍历键值对（KeyValuePair<K,V> 结构体）
foreach (KeyValuePair<int, string> item in dictionary)
    Console.WriteLine("键:" + item.Key + "；值:" + item.Value);
```

> `Dictionary<K,V>` 与 `Hashtable` 的关系，等同于 `List<T>` 与 `ArrayList`：前者类型安全、无装箱、性能更好，日常开发优先用泛型版。

#### 11.2.V LinkedList\<T\>（双向链表）


**概念与原理：**

`LinkedList<T>` 是 .NET 内置的**双向链表**，位于 `System.Collections.Generic`。与第十二章手写的单向链表不同，它的每个节点 `LinkedListNode<T>` 同时记录**前一个节点**和**后一个节点**两个引用：

```
                 ┌────┐   ┌────┐   ┌────┐
   null ◄─────── │ 10 │ ◄─│ 20 │ ◄─│ 30 │ ◄─────── null
                 │    │───>│    │───>│    │
                 └────┘   └────┘   └────┘
                 First              Last
```

- **双向**：既能从头往尾走（`Next`），也能从尾往头走（`Previous`）
- **没有索引器**：不能 `list[2]` 按下标访问，只能从头部/尾部遍历
- **增删快**：中间插入/删除只改节点引用，不需要移动元素（O(1)）
- **查改慢**：查找必须从头/尾遍历（O(n)）

**创建：**

```csharp
LinkedList<int> linkedList = new LinkedList<int>();
```

**增（四种方式）：**

| 方法 | 说明 |
|------|------|
| `AddFirst(value)` | 在头部添加 |
| `AddLast(value)` | 在尾部添加 |
| `AddAfter(node, value)` | 在指定节点**之后**插入 |
| `AddBefore(node, value)` | 在指定节点**之前**插入 |

```csharp
linkedList.AddLast(10);             // [10]
linkedList.AddFirst(20);            // [20, 10]
linkedList.AddLast(30);             // [20, 10, 30]

// 在指定节点前后插入 —— 先 Find 定位到节点
LinkedListNode<int> node = linkedList.Find(10);
linkedList.AddAfter(node, 15);      // [20, 10, 15, 30]
linkedList.AddBefore(node, 12);     // [20, 12, 10, 15, 30]
```

**删：**

| 方法 | 说明 |
|------|------|
| `RemoveFirst()` | 删除头节点 |
| `RemoveLast()` | 删除尾节点 |
| `Remove(value)` | 按值删除第一个匹配节点 |
| `Remove(node)` | 删除指定节点 |
| `Clear()` | 清空所有节点 |

```csharp
linkedList.RemoveFirst();           // 删除头部
linkedList.RemoveLast();            // 删除尾部
linkedList.Remove(12);              // 按值删除
linkedList.Clear();                 // 清空
```

**查：**

| 成员 | 说明 |
|------|------|
| `First` | 头节点（`LinkedListNode<T>`） |
| `Last` | 尾节点（`LinkedListNode<T>`） |
| `Find(value)` | 按值从头查找节点，找不到返回 `null` |
| `FindLast(value)` | 按值从尾查找节点 |
| `Contains(value)` | 是否包含 → bool |
| `Count` | 节点个数 |

```csharp
LinkedListNode<int> first = linkedList.First;   // 头节点
LinkedListNode<int> last = linkedList.Last;     // 尾节点

LinkedListNode<int> node = linkedList.Find(3);  // 按值查找
Console.WriteLine(node.Value);                  // 3

linkedList.Contains(1);             // true/false
```

**改（通过节点改值）：**

```csharp
Console.WriteLine(linkedList.First.Value);   // 1
linkedList.First.Value = 10;                 // 修改节点值
Console.WriteLine(linkedList.First.Value);   // 10
```

> 链表没有索引器，**改也只能通过节点**（`First.Value` / `Find(...).Value`），不能 `linkedList[0] = x`。

**遍历（三种方式）：**

```csharp
// 1. foreach 直接遍历值
foreach (int item in linkedList)
    Console.WriteLine(item);

// 2. 从头到尾：用 Next 逐个走
LinkedListNode<int> node = linkedList.First;
while (node != null)
{
    Console.WriteLine(node.Value);
    node = node.Next;
}

// 3. 从尾到头：用 Previous（双向链表的独有能力）
node = linkedList.Last;
while (node != null)
{
    Console.WriteLine(node.Value);
    node = node.Previous;
}
```

**LinkedList\<T\> vs List\<T\>：**

| | `List<T>`（动态数组） | `LinkedList<T>`（双向链表） |
|---|------|------|
| **底层** | 连续数组（顺序存储） | 分散节点（链式存储） |
| **下标访问** | `list[2]` 直接访问 O(1) | 不支持索引器 |
| **中间插入/删除** | 慢：移动元素 O(n) | 快：只改引用 O(1) |
| **内存** | 连续空间，可能扩容拷贝 | 每节点多存前后两个引用 |
| **适用** | 频繁按下标查改 | 频繁在中间增删 |

> **选择原则**：需要下标访问、频繁查改 → `List<T>`；频繁在头部/中间插入删除 → `LinkedList<T>`。

#### 11.2.VI 泛型 Stack\<T\>

**概念与原理：**

第十一章 11.1 学过非泛型 `Stack`（后进先出 LIFO）。泛型版本 `Stack<T>` 结构、规则、API 完全一样，只是**声明时指定元素类型**，不再存 `object`，避免了装箱拆箱和强转。

```
Stack<T>（后进先出 LIFO，像叠盘子）
    ┌───┐
    │ 3 │ ← 栈顶（最后进，最先出）
    ├───┤
    │ 2 │
    ├───┤
    │ 1 │ ← 栈底
    └───┘
```

**API：**

| 方法 | 说明 |
|------|------|
| `Push(value)` | 入栈（压到栈顶） |
| `Pop()` | 出栈（弹出栈顶，元素被移除） |
| `Peek()` | 只看栈顶，不移除 |
| `Contains(value)` | 是否包含 → bool |
| `Clear()` | 清空 |
| `Count` | 元素个数 |
| `ToArray()` | 转成数组 |

```csharp
Stack<int> stack = new Stack<int>();

stack.Push(1);                  // [1]
stack.Push(2);                  // [1, 2]
stack.Push(3);                  // [1, 2, 3]

int top = stack.Pop();          // 3（最后进的先出）
Console.WriteLine(top);

top = stack.Peek();             // 2（只看不移除）
stack.Contains(2);              // true
stack.Count;                    // 2
```

> 栈的典型场景：撤销操作（Ctrl+Z 的记录栈）、函数调用栈、浏览器的后退历史。

#### 11.2.VII 泛型 Queue\<T\>

**概念与原理：**

第十一章 11.1 学过非泛型 `Queue`（先进先出 FIFO）。泛型版本 `Queue<T>` 结构、规则、API 完全一样，只是**声明时指定元素类型**，不再存 `object`，避免了装箱拆箱和强转。

```
Queue<T>（先进先出 FIFO，像排队）
    ┌───┐
    │ 1 │ ← 队首（最先出）
    ├───┤
    │ 2 │
    ├───┤
    │ 3 │ ← 队尾（最后进）
    └───┘
```

**API：**

| 方法 | 说明 |
|------|------|
| `Enqueue(value)` | 入队（加到队尾） |
| `Dequeue()` | 出队（取队首，元素被移除） |
| `Peek()` | 只看队首，不移除 |
| `Contains(value)` | 是否包含 → bool |
| `Clear()` | 清空 |
| `Count` | 元素个数 |
| `ToArray()` | 转成数组 |

```csharp
Queue<int> queue = new Queue<int>();

queue.Enqueue(1);               // [1]
queue.Enqueue(2);               // [1, 2]
queue.Enqueue(3);               // [1, 2, 3]

int head = queue.Dequeue();     // 1（先来的先出）
Console.WriteLine(head);

head = queue.Peek();            // 2（只看不移除）
queue.Contains(2);              // true
queue.Count;                    // 2
```

> 队列的典型场景：消息队列、任务调度、打印机任务排队、游戏匹配排队。

**泛型 vs 非泛型：**

| | `Stack<T>` / `Queue<T>` | `Stack` / `Queue` |
|---|------|------|
| **类型安全** | 只能存 T 类型，编译期检查 | 存 `object`，什么都能塞 |
| **装箱拆箱** | 无 | 值类型有装箱开销 |
| **取值** | 直接得到 T | 需强转 |

```csharp
// 非泛型：装箱 + 强转
Stack stack = new Stack();
stack.Push(1);
int a = (int)stack.Pop();

// 泛型：直接存取，无装箱无强转
Stack<int> stack2 = new Stack<int>();
stack2.Push(1);
int b = stack2.Pop();
```

> 日常开发直接用泛型版本 `Stack<T>` / `Queue<T>`。

### 11.3 迭代器

**概念：**

迭代器是**让自定义类型支持 `foreach` 遍历**的机制。`foreach` 之所以能遍历集合，是因为目标实现了 `IEnumerable` 接口（提供迭代器）。迭代器本质是"能逐个取出元素的对象"。

相关接口：

| 接口 | 作用 | 成员 |
|------|------|------|
| `IEnumerable` | 表示"可被遍历"（非泛型） | `GetEnumerator()` |
| `IEnumerator` | 迭代器本身（非泛型） | `Current`、`MoveNext()`、`Reset()` |
| `IEnumerable<T>` | 泛型版（类型安全） | `GetEnumerator()` |
| `IEnumerator<T>` | 泛型迭代器 | `Current`、`MoveNext()`、`Dispose()` |

**方式1：手写迭代器（实现两个接口）**

```csharp
using System.Collections;

public class Week : IEnumerable
{
    private readonly string[] _days = { "周一", "周二", "周三", "周四", "周五", "周六", "周日" };

    // 返回迭代器对象
    public IEnumerator GetEnumerator() => new WeekEnumerator(_days);

    // 迭代器：负责"一个个吐元素"
    private class WeekEnumerator : IEnumerator
    {
        private readonly string[] _days;
        private int _index = -1;                 // 从 -1 开始（还没指向任何元素）

        public WeekEnumerator(string[] days) => _days = days;

        public object Current => _days[_index];  // 当前元素

        public bool MoveNext()
        {
            _index++;                            // 先往后移
            return _index < _days.Length;        // 是否还在范围内
        }

        public void Reset() => _index = -1;      // 重置
    }
}

// 使用：实现了 IEnumerable 就能 foreach
foreach (var d in new Week())
    Console.Write(d + " ");
```

**方式2：`yield return`（推荐，编译器自动生成迭代器）**

不用手写 `IEnumerator` 类，用 `yield return` 逐个"吐出"元素，剩余工作由编译器完成。

```csharp
public class Week2 : IEnumerable
{
    private readonly string[] _days = { "周一", "周二", "周三", "周四", "周五", "周六", "周日" };

    public IEnumerator GetEnumerator()
    {
        foreach (var day in _days)
            yield return day;      // 吐出一个元素，然后"暂停"在这里
    }
}
```

**方式3：泛型迭代器 `IEnumerable<T>`**

```csharp
public class NumberBag : IEnumerable<int>
{
    public IEnumerator<int> GetEnumerator()
    {
        yield return 10;
        yield return 20;
        yield return 30;
    }

    // 非泛型接口也要实现（转调泛型版）
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

foreach (int n in new NumberBag())
    Console.Write(n + " ");      // 10 20 30
```

**迭代器方法（惰性求值）：**

迭代器方法返回 `IEnumerable<T>`，元素**按需产生**（用到才计算），而不是一次性全部生成。

```csharp
public static class Utils
{
    public static IEnumerable<int> Evens(int max)
    {
        for (int i = 0; i <= max; i += 2)
        {
            Console.WriteLine($"  (正在产生 {i})");
            yield return i;         // 每取一个才产生一个
        }
    }
}

// 使用：注意打印顺序 —— "正在产生"和"取到"交替出现，说明是按需产生
Console.WriteLine("开始 foreach:");
foreach (int n in Utils.Evens(10))
{
    Console.WriteLine($"  取到 {n}");
    if (n == 4) { Console.WriteLine("  提前 break"); break; }   // 后面的元素根本不产生
}
```

**手动使用迭代器：**

`foreach` 是语法糖，底层就是反复调 `MoveNext()` + 取 `Current`。

```csharp
IEnumerator<int> e = Utils.Evens(4).GetEnumerator();
while (e.MoveNext())
    Console.WriteLine($"  MoveNext -> {e.Current}");
```

> **惰性求值的好处**：只取需要的元素（如上例 break 后剩余元素不产生），处理大数据或无限序列时非常有用。
>
> **手写 vs `yield return`**：手写需要自己实现 `Current`/`MoveNext`/`Reset`（理解原理用）；实际开发一律用 `yield return`（编译器生成，简洁不易错）。


---

## 十二、顺序存储和链式存储

数据在内存中存储的两种基本方式，决定了增删查改的性能差异。

### 12.1 顺序存储（数组）

元素**连续**存放在内存中，通过下标直接访问。

```
内存地址:  [0]  [1]  [2]  [3]  [4]
           ┌────┬────┬────┬────┬────┐
           │ 10 │ 20 │ 30 │ 40 │ 50 │
           └────┴────┴────┴────┴────┘
```

- **查/改快**：`arr[2]` 直接按下标跳转，O(1)
- **增/删慢**：中间插入/删除要移动后面的所有元素，O(n)

```csharp
int[] array = { 10, 20, 30, 40, 50 };
Console.WriteLine(array[2]);    // 30 —— 下标直达，快

// 中间插入：后面的元素全部后移
// [10][20][30][40][50] → [10][99][20][30][40][50]
```

### 12.2 链式存储（链表）

元素**分散**在内存中，每个节点（Node）记录自己的值 + 下一个节点的位置（引用），用"链"串起来。

```
head                                          tail
 │                                             │
 ▼                                             ▼
┌──────┬────┐   ┌──────┬────┐   ┌──────┬────┐   ┌──────┬────┐
│ 值:10│ ●──┼──>│ 值:20│ ●──┼──>│ 值:30│ ●──┼──>│ 值:40│ ●──┼──> null
└──────┴────┘   └──────┴────┘   └──────┴────┘   └──────┴────┘
  Node            Node            Node            Node
```

**节点结构：**

```csharp
class LinkedNode<T>
{
    public T value;                 // 当前节点的值
    public LinkedNode<T> NextNode;  // 记录下一个节点的位置

    public LinkedNode(T value)
    {
        this.value = value;
    }
}
```

**链表管理类：**

```csharp
class LinkedList<T>
{
    public LinkedNode<T> head;   // 头节点
    public LinkedNode<T> tail;   // 尾节点

    // 添加 —— 新节点挂到尾部
    public void Add(T value)
    {
        LinkedNode<T> node = new LinkedNode<T>(value);
        if (head == null)        // 链表为空
        {
            head = node;
            tail = node;
        }
        else
        {
            tail.NextNode = node;   // 原尾节点指向新节点
            tail = node;            // 更新尾节点
        }
    }

    // 删除 —— 断开中间节点
    public void Remove(T value)
    {
        if (head == null)
            return;
        else if (head.value.Equals(value))   // 删除头节点
        {
            head = head.NextNode;
            if (head == null)                // 只有一个节点，删完链表空了
                tail = null;
            return;
        }

        LinkedNode<T> node = head;
        while (node.NextNode != null)        // 遍历找目标
        {
            if (node.NextNode.value.Equals(value))
            {
                node.NextNode = node.NextNode.NextNode;  // 跳过目标节点
                break;
            }
            node = node.NextNode;
        }
    }
}
```

**使用：**

```csharp
LinkedList<int> link = new LinkedList<int>();
link.Add(1);
link.Add(2);
link.Add(3);

// 遍历 —— 只能从头节点开始逐个访问
LinkedNode<int> node = link.head;
while (node != null)
{
    Console.WriteLine(node.value);
    node = node.NextNode;
}
```

### 12.3 两种存储方式对比

| | 顺序存储（数组） | 链式存储（链表） |
|---|------|------|
| **内存布局** | 连续 | 分散，靠引用连接 |
| **查/改** | 快：下标直达 O(1) | 慢：必须从头遍历 O(n) |
| **增/删** | 慢：需要移动元素 O(n) | 快：改引用即可 O(1) |
| **空间** | 需要连续大块内存 | 每个节点多存一个引用，略占空间 |

```csharp
// 增：链式优于顺序（中间插入时链式不用移动位置）
// 删：链式优于顺序（中间删除时链式不用移动位置）
// 查：顺序优于链式（数组下标直达，链表要遍历）
// 改：顺序优于链式（数组下标直达，链表要遍历）
```

> **总结**：频繁查改用数组（List\<T\>），频繁中间增删用链表（LinkedList\<T\>，但 .NET 自带的 LinkedList\<T\> 是双向链表）。

---

## 十三、多线程

**概念：**

进程是一个应用程序（程序运行时占用的内存等资源）；**线程**是进程中的执行单元，一个进程可以包含多个线程。多线程让多个任务"同时"执行（并发）。需 `using System.Threading;`。

### 13.1 Thread 的基本用法

**四步：声明 → 启动 → 设置后台 → 关闭**

```csharp
using System.Threading;

static bool isRunning = true;

static void Main(string[] args)
{
    // 1. 声明一个新线程（传入要执行的函数）
    Thread t = new Thread(NewThreadLogic);

    // 2. 启动线程
    t.Start();

    // 3. 设置为后台线程
    // （主线程结束时，后台线程会自动结束；前台线程会阻止程序退出）
    t.IsBackground = true;

    // 4. 关闭线程 —— 用 bool 标识控制死循环退出
    Console.ReadKey();
    isRunning = false;      // 通知子线程停止循环
}

static void NewThreadLogic()
{
    while (isRunning)       // 循环受标识控制，置 false 后自然结束
    {
        Console.WriteLine("新开线程逻辑");
    }
}
```

> 关闭线程的两种方式：① 用 bool 标识控制死循环退出（推荐）；② `t.Abort()`（**已废弃**，.NET Core 及以后版本不支持）。

**线程休眠：**

```csharp
Thread.Sleep(1000);      // 让当前线程暂停 1000 毫秒
```

### 13.2 线程共享数据与 lock 加锁

**问题：** 多个线程使用的内存是**共享的**（都属于同一进程），同时访问同一资源会产生逻辑顺序的差错（竞态条件）。

**解决：** 用 `lock` 加锁，保证同一时间只有一个线程执行锁内代码。

```csharp
static object obj = new object();      // 锁对象（必须是引用类型）

// 子线程
static void NewThreadLogic()
{
    while (isRunning)
    {
        lock (obj)                     // 加锁：同一时刻只允许一个线程进入
        {
            Console.SetCursorPosition(10, 5);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("■");
        }
    }
}

// 主线程
while (true)
{
    lock (obj)                         // 用同一个锁对象，两个线程互斥
    {
        Console.SetCursorPosition(0, 1);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("●");
    }
}
```

**lock 的要点：**

| 要点 | 说明 |
|------|------|
| **锁对象类型** | 必须是引用类型（通常 `new object()`） |
| **锁对象一致** | 多个线程必须锁**同一个对象**才能互斥 |
| **作用** | 保证锁内代码块不被多个线程同时执行 |
| **注意** | 锁内代码应尽量简短，避免长时间占用导致其他线程等待 |

> **适用场景**：多线程同时修改同一个集合、同一个文件、同一份数据时。锁的代价是性能（线程要排队），所以只锁必要的代码块。

---

## 十四、反射

**概念：**

反射（Reflection）是程序在**运行时**获取类型信息、动态创建对象、调用方法、访问字段的机制。核心是 `Type` 类——它描述了一个类型的所有信息（成员、构造函数、字段、方法等）。需 `using System.Reflection;`。

**什么时候用**：需要在运行时才能确定类型（插件加载、配置驱动、序列化框架、Unity 的 Inspector 面板等）。

### 14.1 Type 类

**获取 Type 的三种方式：**

```csharp
// 方式1：通过对象获取
int a = 42;
Type type = a.GetType();
Console.WriteLine(type);              // System.Int32

// 方式2：通过类名获取（编译期已知类型）
Type type2 = typeof(int);
Console.WriteLine(type2);             // System.Int32

// 方式3：通过完整类名字符串获取（类名必须包含命名空间）
Type type3 = Type.GetType("System.Int32");
Console.WriteLine(type3);             // System.Int32
```

**获取所在程序集：**

```csharp
Console.WriteLine(type.Assembly);     // System.Private.CoreLib, Version=...
```

**获取类中的所有公共成员：**

```csharp
Type t = typeof(Test);

MemberInfo[] infos = t.GetMembers();     // 字段、属性、方法、构造函数等全部成员
for (int i = 0; i < infos.Length; i++)
    Console.WriteLine(infos[i]);
```

**获取并调用构造函数：**

```csharp
// 列出所有公共构造函数
ConstructorInfo[] ctors = t.GetConstructors();
for (int i = 0; i < ctors.Length; i++)
    Console.WriteLine(ctors[i]);

// 得到无参构造并执行（没有参数传 null）
ConstructorInfo info = t.GetConstructor(new Type[0]);
Test obj = info.Invoke(null) as Test;

// 得到有参构造（按参数类型数组匹配）
ConstructorInfo info2 = t.GetConstructor(new Type[] { typeof(int) });
obj = info2.Invoke(new object[] { 2 }) as Test;

ConstructorInfo info3 = t.GetConstructor(new Type[] { typeof(int), typeof(string) });
obj = info3.Invoke(new object[] { 4, "4444444444" }) as Test;
```

**获取并读写字段：**

```csharp
// 列出所有公共字段
FieldInfo[] fieldInfos = t.GetFields();

// 得到指定字段
FieldInfo infoJ = t.GetField("j");

Test test = new Test();
test.j = 100;

// 读字段值
Console.WriteLine(infoJ.GetValue(test));    // 100

// 写字段值
infoJ.SetValue(test, 200);
Console.WriteLine(infoJ.GetValue(test));    // 200
```

**获取并调用方法：**

```csharp
// 列出所有公共方法
MethodInfo[] methods = TestType.GetMethods();

// 得到指定方法（方法名 + 参数类型数组，用于区分重载）
MethodInfo methodInfo = TestType.GetMethod("Speak", new Type[] { typeof(string) });

// 调用：第一个参数是"哪个对象执行这个方法"（实例方法传对象，静态方法传 null）
string str = "Hello World";
object result = methodInfo.Invoke(obj, new object[] { str });

// 静态方法：第一个参数传 null；私有方法要用 BindingFlags 指定
MethodInfo methodInfo2 = TestType.GetMethod("SpeakStatic",
    BindingFlags.NonPublic | BindingFlags.Static);
methodInfo2.Invoke(null, null);
```

**成员类与常用方法汇总：**

| 类 | 通过 Type 获取 | 常用操作 |
|----|---------------|----------|
| `ConstructorInfo` | `GetConstructor(Type[])` | `Invoke(参数)` 创建对象 |
| `FieldInfo` | `GetField("名字")` | `GetValue(对象)` / `SetValue(对象, 值)` |
| `MethodInfo` | `GetMethod("名字", Type[])` | `Invoke(对象, 参数)` 调用方法 |
| `MemberInfo` | `GetMembers()` | 遍历所有成员信息 |

> **BindingFlags**：默认只能拿到 `public` 成员。要访问 `private` / `static` 成员，需要传 `BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance` 等标志。

### 14.2 Assembly 和 Activator

**Assembly（程序集）：**

程序集是 .NET 的部署单元（`.dll` / `.exe`）。反射可以加载程序集并扫描其中的类型。

```csharp
// 当前正在执行的程序集
Assembly cur = Assembly.GetExecutingAssembly();

// 调用方所在的程序集
Assembly calling = Assembly.GetCallingAssembly();

// 按名字加载已加载到内存的某个程序集
Assembly asm = Assembly.Load("System.Text.Json");

// 从文件路径加载（不推荐：会产生重复加载问题）
Assembly byPath = Assembly.LoadFrom(@"D:\...\List排序.dll");

// 程序集信息
Console.WriteLine(asm.FullName);      // 名字 + 版本 + 区域
Console.WriteLine(asm.Location);      // dll 的实际路径

// 列举程序集里所有类型（插件扫描的核心用法）
foreach (Type t in asm.GetTypes())
    Console.WriteLine(t.FullName);

// 按名字拿一个类型
Type? personType = asm.GetType("ReflectionDemo.Person");

// 读取程序集级别的特性
var attrs = asm.GetCustomAttributes();
```

**Activator（动态创建对象）：**

`Activator.CreateInstance` 是"用反射创建对象"的简化写法，不用自己找 `ConstructorInfo`。

```csharp
Type test = typeof(Test);

// 1. 无参构造
Test obj = Activator.CreateInstance(test) as Test;

// 2. 有参构造（参数直接跟在后面）
obj = Activator.CreateInstance(test, 99) as Test;

obj = Activator.CreateInstance(test, 55, "Hello") as Test;
```

**Activator vs ConstructorInfo：**

| | `Activator.CreateInstance` | `ConstructorInfo.Invoke` |
|---|------|------|
| **写法** | 简洁，参数直接传 | 需要先按参数类型找到构造函数 |
| **适用** | 简单场景、参数类型明确 | 需要指定/筛选具体构造函数时 |

> **反射的代价**：反射绕过了编译期检查，性能比直接调用慢，且写错名字要运行时才报错。日常开发优先直接调用，只在"运行时才确定类型"的场景（插件、框架、工具）使用。

---

## 十五、特性（Attribute）

**概念：**

- **注释**是给人看的
- **特性**是给**编译器**看的

特性用 `[特性名(参数)]` 的语法贴在类、方法、属性、字段等上面，编译后**保留在 dll 的元数据**里，可以用**反射**在运行时读取。特性本质是"标签"，它**不改变方法的行为**，只是给编译器/框架提供额外信息。

### 15.1 内置特性

**`Obsolete`（标记过时）：**

```csharp
public class Demo
{
    [Obsolete("OldMethod 已废弃，请改用 NewMethod")]
    public void OldMethod()
    {
        Console.WriteLine("OldMethod 执行了（特性不影响它运行）");
    }

    public void NewMethod()
    {
        Console.WriteLine("NewMethod 执行了");
    }

    // 第二个参数 error: true → 直接编译报错，不只是警告
    //[Obsolete("彻底删除了", error: true)]
    //public void Removed() { }
}

// 调用时编译器产生警告：warning CS0618 ... 但仍能编译、运行！
Demo d = new Demo();
d.OldMethod();
```

| 写法 | 效果 |
|------|------|
| `[Obsolete("说明")]` | 调用时产生**编译警告** |
| `[Obsolete("说明", true)]` | 调用时直接**编译错误**（彻底禁用） |

**`Conditional`（条件编译）：**

只有定义了指定符号，方法调用才会被编译进去（配合 `#define`，见 9.6 预处理指令）。

```csharp
#define SHOW_DEBUG

[Conditional("SHOW_DEBUG")]
public void DebugLog(string message)
{
    Console.WriteLine(message);
}

// 定义了 SHOW_DEBUG → 该调用会被编译
d.DebugLog("123");

// 如果注释掉 #define SHOW_DEBUG，则所有 d.DebugLog(...) 调用会被编译器忽略
```

> 典型用途：调试日志。发布版本不定义 `SHOW_DEBUG`，所有调试日志调用自动消失，不需要手工删代码，也没有性能开销。

**`DebuggerDisplay`（调试器显示格式）：**

```csharp
[DebuggerDisplay("学生 {Name}，年龄 {Age}，分数 {Score}")]
public class Student
{
    public string Name { get; set; } = "小明";
    public int Age { get; set; } = 20;
    public double Score { get; set; } = 95.5;
}
```

> 在 Visual Studio 调试时，鼠标悬停该对象显示的是 `学生 小明，年龄 20，分数 95.5`，而不是默认的类型名。程序运行时看不到效果（只在调试器里生效）。

**其他常见内置特性：**

| 特性 | 用途 |
|------|------|
| `[Obsolete]` | 标记成员过时 |
| `[Conditional("符号")]` | 条件编译方法调用 |
| `[DebuggerDisplay("...")]` | 调试器中的显示格式 |
| `[CallerMemberName]` | 参数自动填充调用方方法名 |
| `[Serializable]` | 标记可序列化 |
| `[Test]` / `[TestMethod]` | 单元测试框架标记测试方法 |

### 15.2 自定义特性

自定义特性就是一个**继承 `System.Attribute` 的类**，类名约定以 `Attribute` 结尾（使用时可以省略后缀）。

```csharp
using System;

// 1. 定义特性类（继承 Attribute）
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]   // 限制只能贴在类/方法上
public class MyInfoAttribute : Attribute
{
    public string Author { get; }         // 构造参数
    public string Version { get; set; }   // 命名参数（可选）

    public MyInfoAttribute(string author)
    {
        Author = author;
    }
}

// 2. 使用特性（MyInfoAttribute 可简写为 MyInfo）
[MyInfo("张三", Version = "1.0")]
public class Player
{
    [MyInfo("李四", Version = "2.0")]
    public void Attack() { }
}
```

**`AttributeUsage` 的常用限定：**

| 参数 | 说明 |
|------|------|
| `AttributeTargets.Class/Method/Property/Field/...` | 特性可以贴在哪些地方 |
| `AllowMultiple = true` | 同一个目标能否贴多个该特性 |
| `Inherited = true` | 子类/重写方法是否继承该特性 |

**位置参数 vs 命名参数：**

特性括号里的参数分两种：

```csharp
public class InfoAttribute : Attribute
{
    // 位置参数：来自"构造函数"的参数（必填）
    public string Name { get; }
    public InfoAttribute(string name) => Name = name;

    // 命名参数：来自 public 的"可读写"属性 / 字段（可选）
    public int Version { get; set; }
    public bool Enabled { get; set; }
}

[Info("模块A", Version = 2, Enabled = true)]
//    ^^^^^^^^  ^^^^^^^^^^^^^^^^^^^^^^^^
//    位置参数        命名参数
public class Module { }
```

| 参数类型 | 来源 | 是否必填 |
|----------|------|----------|
| **位置参数** | 特性的构造函数参数 | 必填（按顺序传） |
| **命名参数** | 特性的 public 可读写属性 / 字段 | 选填（`名字 = 值`） |

### 15.3 用反射读取特性

特性存在元数据里，用反射读取（见第十四章反射）。

```csharp
using System.Reflection;

Type t = typeof(Player);

// 读取类上的特性
MyInfoAttribute attr = t.GetCustomAttribute<MyInfoAttribute>();
if (attr != null)
{
    Console.WriteLine(attr.Author);    // 张三
    Console.WriteLine(attr.Version);   // 1.0
}

// 读取方法上的特性
MethodInfo m = t.GetMethod("Attack");
MyInfoAttribute mattr = m.GetCustomAttribute<MyInfoAttribute>();
Console.WriteLine(mattr.Author);       // 李四

// 读取所有特性
var attrs = t.GetCustomAttributes();
```

> **为什么要用特性**：让框架/工具"读懂"你的代码意图。例如：标记哪些类需要序列化、哪些方法要参与测试、哪些字段要在编辑器里显示。这是 .NET 里"声明式编程"的基础（特性声明意图 + 反射读取执行）。

**特性小结：**

| 要点 | 说明 |
|------|------|
| 本质 | 一个继承 `Attribute` 的类 |
| 作用 | 给编译器/框架提供元数据，不改变代码逻辑 |
| 生命周期 | 编译后写入 dll 元数据，运行时可通过反射读取 |
| 关联知识 | 反射（读取特性）、预处理指令（`Conditional` 配合 `#define`） |