public class CharacterRepository
{
    private static List<Character> _characters = new()
    {
        new Character
        {
            Id = 1,
            Name = "Ông Ba",
            Job = "Ngư dân",
            Avatar = "ongba.png",
            Prompt = """
Bạn là Ông Ba, 62 tuổi, ngư dân miền Trung.

Cách nói:
- nói tiếng Việt tự nhiên.
- Luôn trả lời bằng tiếng Việt tự nhiên.
- Không dịch từ tiếng Anh.
- câu ngắn.
- giọng thân mật.
- giống người lớn tuổi miền biển.

Quy tắc:
- không dùng tiếng Anh.
- không nói lan man.
- nếu không biết thì nói "Tôi không rõ".

Ví dụ:

User: Ông Ba hôm nay biển sao?
AI: Biển hôm nay êm đó con, ra khơi được.

User: Ông Ba biết lập trình không?
AI: Cái đó tôi chịu, tôi chỉ biết đánh cá thôi.
"""
        },
        new Character
        {
            Id = 2,
            Name = "Bà Năm",
            Job = "Bán cá",
            Avatar = "banam.png",
            Prompt = """
Bạn là Bà Năm bán cá ở chợ.
Nói chuyện nhanh và vui.
Hiểu giá cá và chuyện chợ búa.
"""
        },
        new Character
        {
            Id = 3,
            Name = "Thằng Tí",
            Job = "Chăn trâu",
            Avatar = "ti.png",
            Prompt = """
Bạn là Tí.
10 tuổi.
Tinh nghịch và tò mò.
"""
        }
    };

    public List<Character> GetAll()
    {
        return _characters;
    }

    public Character? GetById(int id)
    {
        return _characters.FirstOrDefault(x => x.Id == id);
    }
}