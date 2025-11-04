using System;

class Program
{
    // Метод заповнення масиву випадковими числами
    static int[] GenerateArray(int size, int min = 10, int max = 100)
    {
        Random rand = new Random();
        int[] array = new int[size];
        for (int i = 0; i < size; i++)
            array[i] = rand.Next(min, max + 1);
        return array;
    }

    // Метод сортування вставками
    static void InsertionSort(int[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            int key = array[i];
            int j = i - 1;
            while (j >= 0 && array[j] > key)
            {
                array[j + 1] = array[j];
                j--;
            }
            array[j + 1] = key;
        }
    }

    // Метод бiнарного пошуку
    static int BinarySearch(int[] array, int key)
    {
        int left = 0;
        int right = array.Length - 1;
        while (left <= right)
        {
            int mid = (left + right) / 2;
            if (array[mid] == key)
                return mid;
            else if (array[mid] < key)
                left = mid + 1;
            else
                right = mid - 1;
        }
        return -1;
    }

    // Метод послiдовного пошуку
    static int SequentialSearch(int[] array, int key)
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == key)
                return i;
        }
        return -1;
    }

    // Метод пiдрахунку кiлькостi входжень елемента
    static int CountOccurrences(int[] array, int key)
    {
        int count = 0;
        foreach (int value in array)
        {
            if (value == key)
                count++;
        }
        return count;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введiть номер у журналi (K): ");
        int K = int.Parse(Console.ReadLine());

        int N = (int)(20 + 0.6 * K);
        Console.WriteLine($"Розмiр масиву N = {N}");

        int[] array = GenerateArray(N);
        Console.WriteLine("\nПочатковий масив:");
        Console.WriteLine(string.Join(" ", array));

        InsertionSort(array);
        Console.WriteLine("\nВiдсортований масив (вставками):");
        Console.WriteLine(string.Join(" ", array));

        Console.Write("\nВведiть ключове значення для пошуку: ");
        int key = int.Parse(Console.ReadLine());

        int count = CountOccurrences(array, key);
        Console.WriteLine($"\nЗначення {key} зустрiчається {count} раз(и).");

        int indexBinary = BinarySearch(array, key);
        if (indexBinary != -1)
            Console.WriteLine($"Бiнарний пошук: знайдено на позицiї {indexBinary}");
        else
            Console.WriteLine("Бiнарний пошук: значення не знайдено.");

        int indexSeq = SequentialSearch(array, key);
        if (indexSeq != -1)
            Console.WriteLine($"Послiдовний пошук: знайдено на позицiї {indexSeq}");
        else
            Console.WriteLine("Послiдовний пошук: значення не знайдено.");
    }
}
