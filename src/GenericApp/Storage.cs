class Storage<T>
{
    private T data;

    public void Set(T value)
    {
        data = value;
    }

    public T Get()
    {
        return data;
    }
}