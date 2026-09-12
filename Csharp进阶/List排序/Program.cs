namespace List排序
{
    public class Person : IComparable<Person>
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public int CompareTo(Person other)
        {
            //返回值小于0，放在前面；返回值大于0，放在后面；返回值等于0，位置不变
            if (this.Age > other.Age)
            {
                return 1;
            }
            else if(this.Age == other.Age)
            {
                return 0;
            }
            else
            {
                return -1;
            }
        }

        public override string ToString()
        {
            return $"{Name} ({Age}岁)";
        }
    }

    class ShopItem
    {
        public int id;

        public ShopItem(int id)
        {
            this.id = id;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            #region 自带Sort排序
            Console.WriteLine("List排序");
            List<int> list = new List<int>();
            list.Add(6);
            list.Add(3);
            list.Add(4);
            list.Add(1);
            list.Add(2);
            list.Add(5);
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
            list.Sort();
            Console.WriteLine("排序后");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i]);
            }

            //ArrayList也有Sort方法
            #endregion

            #region IComparable<T> 接口
            List<Person> people = new List<Person>();

            people.Add(new Person("张三", 25));
            people.Add(new Person("李四", 30));
            people.Add(new Person("王五", 20));

            Console.WriteLine("排序前：" + string.Join(", ", people));
            people.Sort();
            Console.WriteLine("排序后：" + string.Join(", ", people));
            #endregion

            #region 委托函数排序
            List<ShopItem> shopItems = new List<ShopItem>();
            shopItems.Add(new ShopItem(3));
            shopItems.Add(new ShopItem(1));
            shopItems.Add(new ShopItem(2));
            shopItems.Add(new ShopItem(5));
            shopItems.Add(new ShopItem(4));

            shopItems.Sort((s1, s2) => s1.id.CompareTo(s2.id));
            shopItems.Sort((s1, s2) => { return s1.id > s2.id ? 1 : -1; }); //不用CompareTo方法，直接用三目运算符比较
            #endregion


        }
    }
}
