// Универсальное хранилище для любого типа T
class Storage<T>
{
    private T data;

     // Сохранение значения
    public void Set(T value)
    {
        data = value;
    }

    // Получение значения
    public T Get()
    {
        return data;
    }
}
