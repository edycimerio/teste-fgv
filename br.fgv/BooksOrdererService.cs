using System.Text.Json;

namespace br.fgv;

/// <summary>
/// Implementacao do servico de ordenacao de livros.
/// As regras podem ser fornecidas via construtor (para testes) ou carregadas de arquivo JSON.
/// </summary>
public class BooksOrdererService : BooksOrderer
{
    private readonly IReadOnlyList<SortingRule>? _rules;

    /// <summary>
    /// Cria uma instancia com as regras especificadas.
    /// </summary>
    public BooksOrdererService(IEnumerable<SortingRule>? rules)
    {
        _rules = rules?.ToList();
    }

    /// <summary>
    /// Cria uma instancia carregando as regras de um arquivo JSON.
    /// </summary>
    public BooksOrdererService(string configFilePath)
    {
        _rules = LoadRulesFromConfig(configFilePath);
    }

    /// <summary>
    /// Ordena a colecao de livros conforme as regras configuradas.
    /// </summary>
    public IEnumerable<Book> Order(IEnumerable<Book> books)
    {
        if (_rules == null)
        {
            throw new OrdenacaoException();
        }

        var bookList = books.ToList();

        if (bookList.Count == 0)
        {
            return Enumerable.Empty<Book>();
        }

        if (_rules.Count == 0)
        {
            return bookList;
        }

        var comparer = new BookComparer(_rules);
        return bookList.OrderBy(b => b, comparer).ToList();
    }

    private static List<SortingRule> LoadRulesFromConfig(string configFilePath)
    {
        if (!File.Exists(configFilePath))
        {
            throw new OrdenacaoException($"Arquivo de configuracao nao encontrado: {configFilePath}");
        }

        var json = File.ReadAllText(configFilePath);
        var config = JsonSerializer.Deserialize<SortingConfiguration>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (config?.SortingRules == null)
        {
            throw new OrdenacaoException("Configuracao invalida: sortingRules nao encontrado.");
        }

        return config.SortingRules
            .Select(r => new SortingRule(
                r.Attribute,
                Enum.Parse<SortDirection>(r.Direction, ignoreCase: true)))
            .ToList();
    }

    private class SortingConfiguration
    {
        public List<SortingRuleConfig>? SortingRules { get; set; }
    }

    private class SortingRuleConfig
    {
        public string Attribute { get; set; } = string.Empty;
        public string Direction { get; set; } = "Ascending";
    }
}
