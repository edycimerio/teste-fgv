namespace br.fgv;

/// <summary>
/// Representa um livro com titulo, nome do autor e ano de edicao.
/// </summary>
public class Book
{
    public string Title { get; }
    public string AuthorName { get; }
    public int EditionYear { get; }

    public Book(string title, string authorName, int editionYear)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
        AuthorName = authorName ?? throw new ArgumentNullException(nameof(authorName));
        EditionYear = editionYear;
    }

    public override string ToString() => $"{Title} - {AuthorName} ({EditionYear})";
}
