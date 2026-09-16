namespace 归并排序
{
    internal class Program
    {
        // 归并排序：分治法（分而治之）
        // 1. 分：把数组不断对半拆，直到每组只剩 1 个元素（天然有序）
        // 2. 治：把两个有序的小组合并成一个有序的大组，逐层向上合并
        static void Main(string[] args)
        {
            Console.WriteLine("归并排序");

            int[] arr = new int[] { 8, 7, 1, 5, 6, 2, 4, 3, 9 };

            Console.WriteLine("排序前：");
            PrintArray(arr);

            // 对整个数组做归并排序
            MergeSort(arr, 0, arr.Length - 1);

            Console.WriteLine("排序后：");
            PrintArray(arr);
        }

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
