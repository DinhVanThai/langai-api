

namespace LangAI.Services
{
    public class NPCService
    {
        public NPC GetNPC(string character)
        {
            if (character == "ongba")  
            {
                return new NPC
                {
                    Name = "Ông Ba",
                    Job = "ngư dân",
                    Personality = "vui tính, từng trải",
                    PromptFile = "ong_ba.txt"
                };
            }

            return new NPC
            {
                Name = "Người làng",
                Job = "nông dân",
                Personality = "hiền lành",
                PromptFile = "default.txt"
            };
        }
    }
}