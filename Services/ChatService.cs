using LangAI.Services;

public class ChatService
{
    private readonly NPCService _npcService;
    private readonly PromptService _promptService;
    private readonly AIService _aiService;
    private readonly ConversationService _conversation;
    private readonly MemoryService _memory;
    private readonly MemoryExtractorService _memoryExtractor;
    public ChatService(
            AIService aiService,
            NPCService npcService,
            PromptService promptService,
             ConversationService conversation,
            MemoryService memory,
            MemoryExtractorService memoryExtractor)
    {
        _aiService = aiService;
        _npcService = npcService;
        _promptService = promptService;
        _conversation = conversation;
        _memory = memory;
        _memoryExtractor = memoryExtractor;
    }
    public async Task<string> Ask(ChatRequest req)
    {
        // 1️⃣ Extract memory từ câu user
            var extracted = await _memoryExtractor.Extract(req.Message);

            foreach (var mem in extracted)
            {
                await _memory.SaveMemory(
                    req.SessionId,
                    mem.Key,
                    mem.Value
                );
            }
        var npc = _npcService.GetNPC(req.Character);

        var history = await _conversation.GetHistory(req.SessionId);
        var prompt = _promptService.Load(npc.PromptFile);
        var conversationText = "";

        foreach (var msg in history)
        {
            conversationText += $"{msg.Role}: {msg.Content}\n";
        }


        var memories = await _memory.SearchMemory(req.SessionId, req.Message);

        var memoryText = "";

        foreach (var m in memories)
        {
            memoryText += $"{m.MemoryKey}:{m.MemoryValue}\n";
        }
        var fullPrompt = prompt + "\n" + $@"
----------------------------------

Thông tin người đang nói chuyện với bạn:
{memoryText}

----------------------------------

Lịch sử trò chuyện gần đây:
{conversationText}

----------------------------------

Người dùng vừa hỏi:
{req.Message}";


        var aiReply = await _aiService.Generate(fullPrompt);

        await _conversation.AddMessage(req.SessionId, "User", req.Message);
        await _conversation.AddMessage(req.SessionId, "AI", aiReply);

        return aiReply;
    }
}