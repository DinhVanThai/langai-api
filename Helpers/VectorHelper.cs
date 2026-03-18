using System.Text.Json;

namespace LangAI.Helpers
{
    public static class VectorHelper
    {
        public static double CosineSimilarity(List<float> v1, List<float> v2)
        {
            double dot = 0;
            double mag1 = 0;
            double mag2 = 0;

            for (int i = 0; i < v1.Count; i++)
            {
                dot += v1[i] * v2[i];
                mag1 += v1[i] * v1[i];
                mag2 += v2[i] * v2[i];
            }

            return dot / (Math.Sqrt(mag1) * Math.Sqrt(mag2));
        }
        public static T SafeDeserialize<T>(string input)
        {
            if (input.StartsWith("\""))
            {
                input = JsonSerializer.Deserialize<string>(input);
            }

            return JsonSerializer.Deserialize<T>(input, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }

}