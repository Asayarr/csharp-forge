namespace 插入排序
{
    internal class Program
    {
        // 插入排序：把每个元素"插入"到前面已排好序部分的正确位置
        // 类似打扑克牌时整理手牌 —— 拿到新牌，从后往前比较，插到合适位置
        static void Main(string[] args)
        {
            Console.WriteLine("插入排序");

            int[] arr = new int[] { 8, 7, 1, 5, 6, 2, 4, 3, 9 };

            Console.WriteLine("排序前：");
            PrintArray(arr);

            #region 插入排序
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
            #endregion

            Console.WriteLine("排序后：");
            PrintArray(arr);
        }

        static void PrintArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }
    }
}
