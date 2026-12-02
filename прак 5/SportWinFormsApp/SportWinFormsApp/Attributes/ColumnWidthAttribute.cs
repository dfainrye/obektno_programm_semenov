namespace SportWinFormsApp.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public sealed class ColumnWidthAttribute : Attribute
{
    public ColumnWidthAttribute(int value)
    {
        Value = value;
    }

    public int Value { get; }
}
