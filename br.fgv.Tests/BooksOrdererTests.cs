using FluentAssertions;
using Xunit;

namespace br.fgv.Tests;

/// <summary>
/// Casos de teste conforme especificado na avaliacao tecnica da FGV.
/// </summary>
public class BooksOrdererTests
{
    private readonly Book _book1 = new("Java How to Program", "Deitel & Deitel", 2007);
    private readonly Book _book2 = new("Patterns of Enterprise Application Architecture", "Martin Fowler", 2002);
    private readonly Book _book3 = new("Head First Design Patterns", "Elisabeth Freeman", 2004);
    private readonly Book _book4 = new("Internet & World Wide Web: How to Program", "Deitel & Deitel", 2007);

    private List<Book> GetTestBooks() => new() { _book1, _book2, _book3, _book4 };

    /// <summary>
    /// Caso 1: Titulo ascendente
    /// Saida esperada: Livros 3, 4, 1, 2
    /// </summary>
    [Fact]
    public void Order_TituloAscendente_RetornaLivros3412()
    {
        // Arrange
        var rules = new List<SortingRule>
        {
            new("Title", SortDirection.Ascending)
        };
        var orderer = new BooksOrdererService(rules);
        var books = GetTestBooks();

        // Act
        var result = orderer.Order(books).ToList();

        // Assert
        result.Should().HaveCount(4);
        result[0].Should().Be(_book3);
        result[1].Should().Be(_book4);
        result[2].Should().Be(_book1);
        result[3].Should().Be(_book2);
    }

    /// <summary>
    /// Caso 2: Autor ascendente, Titulo descendente
    /// Saida esperada: Livros 1, 4, 3, 2
    /// </summary>
    [Fact]
    public void Order_AutorAscTituloDesc_RetornaLivros1432()
    {
        // Arrange
        var rules = new List<SortingRule>
        {
            new("AuthorName", SortDirection.Ascending),
            new("Title", SortDirection.Descending)
        };
        var orderer = new BooksOrdererService(rules);
        var books = GetTestBooks();

        // Act
        var result = orderer.Order(books).ToList();

        // Assert
        result.Should().HaveCount(4);
        result[0].Should().Be(_book1);
        result[1].Should().Be(_book4);
        result[2].Should().Be(_book3);
        result[3].Should().Be(_book2);
    }

    /// <summary>
    /// Caso 3: Edicao descendente, Autor descendente, Titulo ascendente
    /// Saida esperada: Livros 4, 1, 3, 2
    /// </summary>
    [Fact]
    public void Order_EdicaoDescAutorDescTituloAsc_RetornaLivros4132()
    {
        // Arrange
        var rules = new List<SortingRule>
        {
            new("EditionYear", SortDirection.Descending),
            new("AuthorName", SortDirection.Descending),
            new("Title", SortDirection.Ascending)
        };
        var orderer = new BooksOrdererService(rules);
        var books = GetTestBooks();

        // Act
        var result = orderer.Order(books).ToList();

        // Assert
        result.Should().HaveCount(4);
        result[0].Should().Be(_book4);
        result[1].Should().Be(_book1);
        result[2].Should().Be(_book3);
        result[3].Should().Be(_book2);
    }

    /// <summary>
    /// Caso 4: Regras nulas
    /// Deve lancar OrdenacaoException
    /// </summary>
    [Fact]
    public void Order_RegrasNulas_LancaOrdenacaoException()
    {
        // Arrange
        var orderer = new BooksOrdererService(rules: null);
        var books = GetTestBooks();

        // Act
        Action act = () => orderer.Order(books).ToList();

        // Assert
        act.Should().Throw<OrdenacaoException>();
    }

    /// <summary>
    /// Caso 5: Conjunto vazio
    /// Deve retornar conjunto vazio
    /// </summary>
    [Fact]
    public void Order_ConjuntoVazio_RetornaConjuntoVazio()
    {
        // Arrange
        var rules = new List<SortingRule>
        {
            new("Title", SortDirection.Ascending)
        };
        var orderer = new BooksOrdererService(rules);
        var books = new List<Book>();

        // Act
        var result = orderer.Order(books).ToList();

        // Assert
        result.Should().BeEmpty();
    }
}
