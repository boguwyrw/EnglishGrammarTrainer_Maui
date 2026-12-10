using System.Net.Http.Json;
using System.Text.Json;

namespace EnglishGrammarTrainer.Services;

public class GeminiApiService
{
    private readonly HttpClient _httpClient;

    private const string ApiUrl =
        "https://english-grammar-trainer.boguwyrw.workers.dev/";

    public GeminiApiService()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(120)
        };
    }

    public async Task<string> GenerateContentAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        using var response = await SendWithRetryAsync(
            request,
            cancellationToken);

        string responseBody =
            await response.Content.ReadAsStringAsync(
                cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Gemini API error ({(int)response.StatusCode}): " +
                responseBody);
        }

        using var document = JsonDocument.Parse(responseBody);

        var root = document.RootElement;

        if (root.TryGetProperty("candidates", out var candidates)
            && candidates.GetArrayLength() > 0
            && candidates[0].TryGetProperty("content", out var content)
            && content.TryGetProperty("parts", out var parts))
        {
            var texts = new List<string>();

            foreach (var part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("thought", out var thought)
                    && thought.ValueKind == JsonValueKind.True)
                {
                    continue;
                }

                if (part.TryGetProperty("text", out var text))
                {
                    texts.Add(text.GetString() ?? string.Empty);
                }
            }

            string result = string.Concat(texts).Trim();

            if (!string.IsNullOrWhiteSpace(result))
                return result;
        }

        throw new InvalidOperationException(
            "Gemini returned an empty response.");
    }

    private async Task<HttpResponseMessage> SendWithRetryAsync(
    object request,
    CancellationToken cancellationToken)
    {
        const int maxAttempts = 3;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            var response = await _httpClient.PostAsJsonAsync(
                ApiUrl,
                request,
                cancellationToken);

            if ((int)response.StatusCode != 503 ||
                attempt == maxAttempts)
            {
                return response;
            }

            response.Dispose();

            await Task.Delay(
                TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                cancellationToken);
        }

        throw new InvalidOperationException(
            "Gemini API is unavailable.");
    }
}