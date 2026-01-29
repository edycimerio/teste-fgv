namespace br.fgv;

/// <summary>
/// Excecao lancada quando as regras de ordenacao sao invalidas ou nulas.
/// </summary>
public class OrdenacaoException : Exception
{
    public OrdenacaoException() : base("As regras de ordenacao nao podem ser nulas.")
    {
    }

    public OrdenacaoException(string message) : base(message)
    {
    }

    public OrdenacaoException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
