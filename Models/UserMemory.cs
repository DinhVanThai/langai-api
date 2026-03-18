namespace LangAI.Models
{
    public class UserMemory
    {
        public int Id { get; set; }

        public string SessionId { get; set; }

        public string MemoryKey { get; set; }

        public string MemoryValue { get; set; }

        public string Embedding { get; set; }
    }
}