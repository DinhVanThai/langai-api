using System.Text;
using System.Text.Json;

public class AIService
{
    private readonly HttpClient _http;

    public AIService(HttpClient http)
    {
        _http = http;
    }
    public async Task<string> Generate(string prompt)
    {
        var body = new
        {
            model = "qwen2",
            prompt = prompt,
            stream = false,
            options = new
            {
                temperature = 0.6,
                top_p = 0.9,
                num_predict = 120
            }
        };

        var json = JsonSerializer.Serialize(body);

        var response = await _http.PostAsync(
            "http://localhost:11434/api/generate",
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        var result = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(result);

        return doc.RootElement.GetProperty("response").GetString();
    }
}