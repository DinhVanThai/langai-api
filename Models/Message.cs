public class Message
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int CharacterId { get; set; }

    public string Role { get; set; } = ""; // user hoặc ai

    public string Content { get; set; } = "";

    public DateTime Time { get; set; }
}