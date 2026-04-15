using System;

public static class Helper
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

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