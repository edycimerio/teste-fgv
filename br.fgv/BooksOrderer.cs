namespace br.fgv;

/// <summary>
/// Interface do servico de ordenacao de livros.
/// </summary>
public interface BooksOrderer
{
    /// <summary>
    /// Ordena a colecao de livros conforme as regras configuradas.
    /// </summary>
    IEnumerable<Book> Order(IEnumerable<Book> books);
}
