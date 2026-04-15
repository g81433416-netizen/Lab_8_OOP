public static class Calculator
{
    public static T Max<T>(T a, T b) where T : System.IComparable<T>
    {
        return a.CompareTo(b) > 0 ? a : b;
    }
}