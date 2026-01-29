namespace br.fgv;

/// <summary>
/// Representa uma regra de ordenacao com nome do atributo e direcao.
/// </summary>
public class SortingRule
{
    public string Attribute { get; }
    public SortDirection Direction { get; }

    public SortingRule(string attribute, SortDirection direction)
    {
        Attribute = attribute ?? throw new ArgumentNullException(nameof(attribute));
        Direction = direction;
    }
}
