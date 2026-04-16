// Класс с ограничением типа
    public static class Calculator
{
    // Ограничение: T должен уметь сравниваться
    public static T Max<T>(T a, T b) where T : System.IComparable<T>
    {
        // CompareTo:
        // > 0 → a больше
        // < 0 → b больше
        return a.CompareTo(b) > 0 ? a : b;
    }
}
