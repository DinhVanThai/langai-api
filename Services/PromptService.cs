namespace LangAI.Services
{
    public class PromptService
    {
        public string Load(string file)
        {
            var path = Path.Combine("Prompts", file);
            return File.ReadAllText(path);
        }
    }
}