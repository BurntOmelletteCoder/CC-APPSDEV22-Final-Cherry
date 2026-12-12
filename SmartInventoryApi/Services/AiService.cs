using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SmartInventoryApi.Services;

public class AiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public AiService(HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    // Generate AI reorder suggestions
    public async Task<string> GetRecommendation(string prompt)
    {
        var apiKey = _configuration["Groq:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Groq API key is missing.");
        }

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.groq.com/openai/v1/chat/completions");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);

        request.Content = JsonContent.Create(new
        {
            model = "openai/gpt-oss-20b",

            messages = new[]
            {
                new
                {
                    role = "system",
                    content = "You are an inventory assistant. Analyze stock and sales history. Suggest reorder quantities and explain your recommendations clearly."
                },

                new
                {
                    role = "user",
                    content = prompt
                }
            },

            temperature = 0.3
        });

        using var response = await _httpClient.SendAsync(request);

        if ((int)response.StatusCode == 429)
        {
            throw new HttpRequestException(
                "AI rate limit reached. Please try again later.");
        }

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(json);

        return document.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "No recommendation available.";
    }
}