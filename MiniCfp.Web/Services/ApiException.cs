namespace MiniCfp.Web.Services;

/// <summary>Erro geral da API (fora do ar, resposta inesperada, 404 etc.). A mensagem pode ser exibida ao usuário.</summary>
public class ApiException : Exception
{
    public ApiException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
