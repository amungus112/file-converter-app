using System.Collections.ObjectModel;

namespace BatchConversion.App.Models;

public class FormatCategory
{
    public FormatCategory(string name, IEnumerable<FormatOption> formats)
    {
        Name = name;
        Formats = new ObservableCollection<FormatOption>(formats);
    }

    public string Name { get; }

    public ObservableCollection<FormatOption> Formats { get; }

    public override string ToString() => Name;
}
