namespace LangAI.Models
{
    public class MemoryExtraction
    {
        public List<MemoryItem> Memories { get; set; }
    }

    public class MemoryItem
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}