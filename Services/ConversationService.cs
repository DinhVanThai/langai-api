using LangAI.Data;
using Microsoft.EntityFrameworkCore;

public class ConversationService
{
    private readonly AppDbContext _db;

    public ConversationService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ChatMessage>> GetHistory(string sessionId)
    {
        return await _db.ChatMessages
            .Where(x => x.SessionId == sessionId)
            .OrderBy(x => x.CreatedAt)
            .Take(10)
            .ToListAsync();
    }

    public async Task AddMessage(string sessionId, string role, string content)
    {
        var message = new ChatMessage
        {
            SessionId = sessionId,
            Role = role,
            Content = content,
            CreatedAt = DateTime.UtcNow
        };

        _db.ChatMessages.Add(message);
        await _db.SaveChangesAsync();
    }
}