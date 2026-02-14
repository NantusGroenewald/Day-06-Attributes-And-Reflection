[AttributeUsage(AttributeTargets.Property)] 
public class ValidRangeAttribute : Attribute
{
    public int Min { get; }
    public int Max { get; }

    public ValidRangeAttribute(int min, int max)
    {
        Min = min;
        Max = max;
    }
}
