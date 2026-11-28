namespace OhMyPi.VisualStudio.UI.Model;

/// <summary>
/// Represents a configuration option for a provider, specifying its name and associated count.
/// </summary>
internal sealed class ProviderOption
{
    public ProviderOption(string name, int count)
    {
        Name = name;
        Count = count;
    }

    public string Name { get; }

    public int Count { get; }
}
