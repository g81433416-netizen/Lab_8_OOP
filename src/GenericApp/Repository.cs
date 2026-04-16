using System;
using System.Collections.Generic;

// Ограничение: только классы (reference types)
public class Repository<T> where T : class
{
    private List<T> items = new List<T>();

    // Добавление объекта
    public void Add(T item)
    {
        items.Add(item);
    }
    
    // Получить все объекты
    public void PrintAll()
    {
        foreach (var item in items)
        {
            Console.WriteLine(item);
        }
    }
}
