namespace SportWinFormsApp.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public sealed class ColumnVisibleAttribute : Attribute
{
    public ColumnVisibleAttribute(bool value)
    {
        Value = value;
    }

    public bool Value { get; }
}
