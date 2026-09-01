namespace Creatoraven.Modules.Research.Domain;

public sealed record SourceLocation
{
    public SourceLocation(
        SourceLocationKind sourceLocationKind,
        string? locator = null)
    {
        if (sourceLocationKind is not SourceLocationKind.WholeDocument)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(locator);
        }

        SourceLocationKind = sourceLocationKind;
        Locator = locator;
    }

    public SourceLocationKind SourceLocationKind { get; }

    public string? Locator { get; }
}

public enum SourceLocationKind
{
    WholeDocument,
    HtmlSelector,
    Section,
    Page
}