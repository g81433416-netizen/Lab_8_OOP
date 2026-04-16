using System;

class Program
{
    static void Main()
    {
        //обобщенный класс
        Console.WriteLine("=== STEP 7: WITHOUT GENERICS ===");
        
         // Создаём хранилище для int
        IntStorage intStorage = new IntStorage();
        intStorage.Set(100);
        Console.WriteLine(intStorage.Get());

        StringStorage stringStorage = new StringStorage();
        stringStorage.Set("Hello Generics");
        Console.WriteLine(stringStorage.Get());

        Console.WriteLine("\n=== STEP 8: GENERICS ===");
        
        //хранилище для инт
        Storage<int> intGen = new Storage<int>();
        intGen.Set(200);
        Console.WriteLine(intGen.Get());
        
        //хранилище для стринг
        Storage<string> strGen = new Storage<string>();
        strGen.Set("Generic String");
        Console.WriteLine(strGen.Get());

        //обобщенные методы
        Console.WriteLine("\n=== STEP 9: METHODS ===");

        int a = 5, b = 10;
        // Передаём по ссылке (ref)
        Helper.Swap(ref a, ref b);
        Console.WriteLine($"Swap: a={a}, b={b}");

        // Тест метода вывода массива
        int[] nums = { 1, 2, 3 };
        Helper.PrintArray(nums);

        string[] words = { "A", "B", "C" };
        Helper.PrintArray(words);

        //ограничения типов
        Console.WriteLine("\n=== STEP 10: CONSTRAINTS ===");

        Console.WriteLine(Calculator.Max(5, 9));
        Console.WriteLine(Calculator.Max("apple", "banana"));

        //репозиторий
        Console.WriteLine("\n=== STEP 11: REPOSITORY ===");

        Repository<User> users = new Repository<User>();
        users.Add(new User { Id = 1, Name = "Alex" });
        users.Add(new User { Id = 2, Name = "Bob" });

        users.PrintAll();

        Repository<Product> products = new Repository<Product>();
        products.Add(new Product { Id = 1, Title = "Laptop" });
        products.Add(new Product { Id = 2, Title = "Phone" });

        products.PrintAll();
    }
}

class IntStorage
{
    private int data;

    public void Set(int value)
    {
        data = value;
    }

    public int Get()
    {
        return data;
    }
}

class StringStorage
{
    private string data;

    public void Set(string value)
    {
        data = value;
    }

    public string Get()
    {
        return data;
    }
}
