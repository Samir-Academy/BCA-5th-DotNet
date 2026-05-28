class BubbleSortAlgorithm
{
    public static void Sort()
    {
        int[] numbers = { 15, 2, 9, 7, 5, 11, 3, 6, 8, 4 };  
        
        int n = numbers.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (numbers[j] > numbers[j + 1])
                {
                    int temp = numbers[j];
                    numbers[j] = numbers[j + 1];
                    numbers[j + 1] = temp;
                }
            }
        }
        
        Console.WriteLine("Sorted numbers using Bubble Sort: ");
        foreach (int num in numbers)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();
    }
}
