namespace MiniCfp.Web.Services;

/// <summary>Erros de validação (400) organizados por campo: title, speakerName, eventId.</summary>
public class ApiValidationException : ApiException
{
    private readonly Dictionary<string, string[]> _errors;

    public ApiValidationException(IDictionary<string, string[]> errors)
        : base("Há campos com valores inválidos.")
    {
        _errors = new Dictionary<string, string[]>(errors, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyDictionary<string, string[]> Errors => _errors;

    /// <summary>Mensagens do campo informado (sem diferenciar maiúsculas); vazio se não houver.</summary>
    public string[] ErrorsFor(string field) =>
        _errors.TryGetValue(field, out var messages) ? messages : [];
}
