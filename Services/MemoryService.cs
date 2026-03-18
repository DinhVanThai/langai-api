using System.Text.Json;
using LangAI.Data;
using LangAI.Models;
using LangAI.Helpers;

namespace LangAI.Services
{
    public class MemoryService
    {
        private readonly AppDbContext _db;
        private readonly EmbeddingService _embedding;

        public MemoryService(AppDbContext db, EmbeddingService embedding)
        {
            _db = db;
            _embedding = embedding;
        }

        public async Task SaveMemory(
            string sessionId,
            string key,
            string value)
        {
            var text = key + ":" + value;

            var vector = await _embedding.CreateEmbedding(text);

            var json = JsonSerializer.Serialize(vector);

            var memory = new UserMemory
            {
                SessionId = sessionId,
                MemoryKey = key,
                MemoryValue = value,
                Embedding = json
            };

            _db.UserMemories.Add(memory);

            await _db.SaveChangesAsync();
        }

        public async Task<List<UserMemory>> SearchMemory(
            string sessionId,
            string query)
        {
            var queryVector = await _embedding.CreateEmbedding(query);

            var memories = _db.UserMemories
                .Where(x => x.SessionId == sessionId)
                .ToList();

            var scored = memories
                .Select(m => new
                {
                    Memory = m,
                    Score = VectorHelper.CosineSimilarity(
                        queryVector,
                        JsonSerializer.Deserialize<List<float>>(m.Embedding)
                    )
                })
                .OrderByDescending(x => x.Score)
                .Take(5)
                .Select(x => x.Memory)
                .ToList();

            return scored;
        }
    }
}