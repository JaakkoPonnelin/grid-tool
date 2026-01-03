public class Values<T>
{
    public T Value { get; set; }
    public T Min { get; private set; }
    public T Max { get; private set; }

    public Values(T min, T max, T value)
    {
        Min = min;
        Max = max;
        Value = value;
    }

    public void SetValue(T newValue)
    {
        Value = newValue;
    }
}