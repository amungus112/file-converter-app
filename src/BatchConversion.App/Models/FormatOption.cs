namespace BatchConversion.App.Models;

public class FormatOption
{
    public FormatOption(string name, string extension, string categoryKey)
    {
        Name = name;
        Extension = extension;
        CategoryKey = categoryKey;
    }

    public string Name { get; }

    public string Extension { get; }

    public string CategoryKey { get; }

    public override string ToString() => Name;
}
