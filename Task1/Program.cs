namespace Task1
{
    internal class Program
    {
        static string[] FindMostFrequentStringLengths(string[] arr)
        {
            if(arr == null)
            {
                throw new ArgumentNullException(nameof(arr), "Input array cannot be null.");
            }
            if(arr.Length == 0)
            {
                return arr;
            }
            var groups = arr.GroupBy(s => s.Length);

            int maxFreq = groups.Max(g => g.Count());

            return groups
                    .Where(g => g.Count() == maxFreq)
                    .SelectMany(g => g)
                    .ToArray();
        }
        
        static void PrintArray(string[] arr)
        {
            Console.Write("Array [" + string.Join(", ", arr) + "]\n");

            string[] result = FindMostFrequentStringLengths(arr);

            Console.WriteLine("Result: [" + string.Join(", ", result) + "]\n");
        }

        static void Main(string[] args)
        {
            //TC1: The number of elements which have shorter lenght are more than longer length elements
            //Expected output: ["ab", "cd", "gh"]
            string[] arr1 = ["a", "ab", "abc", "cd", "def", "gh"];
            //TC2: The same length elements with the same frequency
            //Expected output: ["ab", "ee", "def", "fgh"]
            string[] arr2 = ["a", "ab", "def", "fgh", "ee"];
            //TC3: Empty array
            //Expected output: []
            string[] arr3 = [];
            //TC4: The number of elements which have longer lenght are more than shorter length elements
            //Expected output: ["abd", "abc", "def"]
            string[] arr4 = ["a", "abd", "abc", "cd", "def", "gh"];
            //TC5: Null array
            //Expected output: Null exception is caught
            string[] arr5 = null;



            Console.WriteLine("TC1 - The number of elements which have shorter lenght are more than longer length elements");
            Console.WriteLine("Expected output: [ab, cd, gh]");
            PrintArray(arr1);

            Console.WriteLine("TC2 - The same length elements with the same frequency");
            Console.WriteLine("Expected output: [ab, ee, def, fgh]");
            PrintArray(arr2);

            Console.WriteLine("TC3 - Empty array");
            Console.WriteLine("Expected output:[]");
            PrintArray(arr3);

            Console.WriteLine("TC4 - The number of elements which have longer lenght are more than shorter length elements");
            Console.WriteLine("Expected output: [abd, abc, def]");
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
