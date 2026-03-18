using System.Text.Json;
using LangAI.Models;

namespace LangAI.Services
{
    public class MemoryExtractorService
    {
        private readonly AIService _ai;

        public MemoryExtractorService(AIService ai)
        {
            _ai = ai;
        }

        public async Task<List<MemoryItem>> Extract(string message)
        {
            var prompt = $$"""
            Trích xuất thông tin quan trọng của người dùng.

            Chỉ lấy các thông tin như:
            - tên
            - sở thích
            - nghề nghiệp
            - mục tiêu
            - thông tin cá nhân

            Giữ nguyên tiếng Việt của nội dung.
            Quy tắc rất quan trọng:
            - Chỉ trích xuất thông tin nếu nó thực sự xuất hiện trong câu.
            - Không suy đoán.
            - Không tạo dữ liệu mới.
            - Không dùng các giá trị như "không có", "không rõ", "không được cung cấp".
            - Nếu một loại thông tin không xuất hiện thì KHÔNG trả trường đó.

            Chỉ trả JSON. Không giải thích.

            {
            "memories":[
                {"key":"...","value":"..."}
            ]
            }

            Câu: {{message}}
            """;

            var result = await _ai.Generate(prompt);

            result = result
                .Replace("```json", "")
                .Replace("```", "");
            result = result.Trim();

            if (result.StartsWith("\""))
            {
                result = JsonSerializer.Deserialize<string>(result);
            }

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var data = JsonSerializer.Deserialize<MemoryExtraction>(result, options);
                return data?.Memories ?? new List<MemoryItem>();
            }
            catch
            {
                return new List<MemoryItem>();
            }
        }
    }
}