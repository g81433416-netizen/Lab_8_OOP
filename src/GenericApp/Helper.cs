using System;

public static class Helper
{
    // Получение значения
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    // Метод для вывода массива любого типа
    public static void PrintArray<T>(T[] array)
    {
        Console.Write("[ ");

        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i]);

            if (i < array.Length - 1)
                Console.Write(", ");
        }

        Console.WriteLine(" ]");
    }
}
