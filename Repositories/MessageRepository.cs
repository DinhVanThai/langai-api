public class MessageRepository
{
    private static List<Message> _messages = new();

    public void Add(Message msg)
    {
        _messages.Add(msg);
    }

    public List<Message> GetHistory(int userId, int characterId)
    {
        return _messages
            .Where(x => x.UserId == userId && x.CharacterId == characterId)
            .OrderByDescending(x => x.Time)
            .Take(10)
            .Reverse()
            .ToList();
    }
}