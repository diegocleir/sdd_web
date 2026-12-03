using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MiniCfp.Web.Models;

namespace MiniCfp.Web.Services;

public class CfpApiClient
{
    private const string GeneralError = "Não foi possível se comunicar com o servidor. Tente novamente.";
    private static readonly string[] TalkFields = ["title", "speakerName", "eventId"];

    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    private readonly HttpClient _http;

    public CfpApiClient(HttpClient http) => _http = http;

    public async Task<IReadOnlyList<EventResponse>> GetEventsAsync()
    {
        using var response = await SendAsync(() => _http.GetAsync("api/events"));
        await EnsureSuccessAsync(response);
        return await ReadAsync<List<EventResponse>>(response) ?? [];
    }

    public async Task<IReadOnlyList<TalkResponse>> GetTalksAsync()
    {
        using var response = await SendAsync(() => _http.GetAsync("api/talks"));
        await EnsureSuccessAsync(response);
        return await ReadAsync<List<TalkResponse>>(response) ?? [];
    }

    public async Task<TalkResponse> SubmitTalkAsync(CreateTalkRequest request)
    {
        var body = new { title = request.Title, speakerName = request.SpeakerName, eventId = request.EventId };
        using var response = await SendAsync(() => _http.PostAsJsonAsync("api/talks", body, JsonOptions));

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var problem = await TryReadAsync<ValidationProblem>(response);
            var errors = problem?.Errors;
            if (errors is { Count: > 0 } && errors.Keys.Any(k => TalkFields.Contains(k, StringComparer.OrdinalIgnoreCase)))
                throw new ApiValidationException(errors);
            throw new ApiException(GeneralError);
        }

        await EnsureSuccessAsync(response);
        return await ReadAsync<TalkResponse>(response) ?? throw new ApiException(GeneralError);
    }

    public async Task UpdateStatusAsync(int id, TalkStatus status)
    {
        if (status is not (TalkStatus.Approved or TalkStatus.Rejected))
            throw new ArgumentException("O status deve ser Approved ou Rejected.", nameof(status));

        using var response = await SendAsync(
            () => _http.PatchAsJsonAsync($"api/talks/{id}/status", new { status }, JsonOptions));

        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new ApiException("Palestra não encontrada.");
        if (response.StatusCode == HttpStatusCode.BadRequest)
            throw new ApiException("Não foi possível alterar o status. Só palestras pendentes podem ser avaliadas.");

        await EnsureSuccessAsync(response);
    }

    private static async Task<HttpResponseMessage> SendAsync(Func<Task<HttpResponseMessage>> send)
    {
        try
        {
            return await send();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new ApiException(GeneralError, ex);
        }
    }

    private static Task EnsureSuccessAsync(HttpResponseMessage response) =>
        response.IsSuccessStatusCode ? Task.CompletedTask : throw new ApiException(GeneralError);

    private static async Task<T?> ReadAsync<T>(HttpResponseMessage response)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or HttpRequestException)
        {
            throw new ApiException(GeneralError, ex);
        }
    }

    private static async Task<T?> TryReadAsync<T>(HttpResponseMessage response)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or HttpRequestException)
        {
            return default;
        }
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }

    // HttpValidationProblemDetails não existe no Blazor WASM; lemos só o que interessa do 400.
    private sealed record ValidationProblem(Dictionary<string, string[]>? Errors);
}
