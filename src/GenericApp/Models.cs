public class User
{
    public int Id { get; set; }
    public string Name { get; set; }

    public override string ToString()
    {
        return $"User: {Id}, {Name}";
    }
}

public class Product
{
    public int Id { get; set; }
    public string Title { get; set; }

    public override string ToString()
    {
        return $"Product: {Id}, {Title}";
    }
}