namespace 希尔排序
{
    internal class Program
    {
        // 希尔排序：插入排序的改进版
        // 先按较大的"增量"分组做插入排序（让元素能大步移动），
        // 再逐渐缩小增量，最后增量为 1 时做一次普通插入排序
        static void Main(string[] args)
        {
            Console.WriteLine("希尔排序");

            int[] arr = new int[] { 8, 7, 1, 5, 6, 2, 4, 3, 9 };

            Console.WriteLine("排序前：");
            PrintArray(arr);

            #region 希尔排序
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

                Console.WriteLine($"gap = {gap} 时：");
                PrintArray(arr);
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
