using System.Net.Http.Json;

namespace LangAI.Services
{
    public class EmbeddingService
    {
        private readonly HttpClient _http;

        public EmbeddingService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<float>> CreateEmbedding(string text)
        {
            var request = new
            {
                model = "nomic-embed-text",
                prompt = text
            };

            var response = await _http.PostAsJsonAsync(
                "http://localhost:11434/api/embeddings",
                request
            );

            var data = await response.Content.ReadFromJsonAsync<OllamaEmbedding>();
            Console.WriteLine(data);
            return data.embedding;
        }
    }

    public class OllamaEmbedding
    {
        public List<float> embedding { get; set; }
    }
}