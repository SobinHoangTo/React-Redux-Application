namespace Task2
{
    internal class Program
    {
        static int[] BubbleSort(int[] arr)
        {
            int temp;
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
            return arr;
        }

        static int SumTwoLargestNumbers(int[] arr)
        {
            arr = BubbleSort(arr);
            int sum = 0;

            if (arr.Length < 1)
            {
                return sum;
            }
            else if (arr.Length == 1)
            {
                return arr[0];
            }
            for (int i = arr.Length - 1; i >= arr.Length - 2; i--)
            {
                sum += arr[i];
            }
            return sum;
        }

        static void PrintArray(int[] arr)
        {
            Console.Write("Array [" + string.Join(", ", arr) + "]\n");

            Console.WriteLine("Result: " + SumTwoLargestNumbers(arr) + "\n");
        }

        static void Main(string[] args)
        {
            //TC1: Normal case with more than 2 elements in array
            int[] arr1 = [6, 11, 2, 7, 8, 9, 9];
            //TC2: 1 element in array. Out should be the only element in the array
            int[] arr2 = [0];
            //TC3: empty array. output should be 0
            int[] arr3 = [];
            //TC4: 2 largest numbers are the same
            int[] arr4 = [6, 2, 7, 8, 9, 9];
            //TC5: Null array
            int[] arr5 = null;

            Console.WriteLine("TC1 - Normal case");
            PrintArray(arr1);

            Console.WriteLine("TC2 - 1 element in array 2");
            PrintArray(arr2);

            Console.WriteLine("TC3- Empty array");
            PrintArray(arr3);

            Console.WriteLine("TC4 - 2 largest numbers are the same");
            PrintArray(arr4);

            Console.WriteLine("TC5 - Null array");
            Console.WriteLine("Expected output: Null exception is caught");
            try
            {
                PrintArray(arr5);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
