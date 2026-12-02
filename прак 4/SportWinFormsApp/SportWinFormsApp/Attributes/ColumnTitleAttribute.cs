namespace SportWinFormsApp.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public sealed class ColumnTitleAttribute : Attribute
{
    public ColumnTitleAttribute(string value)
    {
        Value = value;
    }

    public string Value { get; }
}
