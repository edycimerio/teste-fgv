using System.Reflection;

namespace br.fgv;

/// <summary>
/// Comparador que ordena livros com base em uma lista de regras.
/// Usa reflection para acessar propriedades dinamicamente.
/// </summary>
internal class BookComparer : IComparer<Book>
{
    private readonly IReadOnlyList<SortingRule> _rules;
    private readonly Dictionary<string, PropertyInfo> _propertyCache;

    public BookComparer(IEnumerable<SortingRule> rules)
    {
        _rules = rules.ToList();
        _propertyCache = typeof(Book)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);
    }

    public int Compare(Book? x, Book? y)
    {
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        foreach (var rule in _rules)
        {
            var comparison = CompareByRule(x, y, rule);
            if (comparison != 0)
                return comparison;
        }

        return 0;
    }

    private int CompareByRule(Book x, Book y, SortingRule rule)
    {
        if (!_propertyCache.TryGetValue(rule.Attribute, out var property))
        {
            throw new OrdenacaoException($"Atributo desconhecido: {rule.Attribute}");
        }

        var valueX = property.GetValue(x);
        var valueY = property.GetValue(y);

        int comparison;
        if (valueX is IComparable comparableX)
        {
            comparison = comparableX.CompareTo(valueY);
        }
        else
        {
            comparison = string.Compare(valueX?.ToString(), valueY?.ToString(), StringComparison.Ordinal);
        }

        return rule.Direction == SortDirection.Descending ? -comparison : comparison;
    }
}
