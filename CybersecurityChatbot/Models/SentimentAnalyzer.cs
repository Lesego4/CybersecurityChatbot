namespace CybersecurityChatbot.Models
{
    public class SentimentAnalyzer
    {
        public string AnalyzeSentiment(string text)
        {
            string lower = text.ToLower();

            if (lower.Contains("worried") || lower.Contains("scared") || lower.Contains("nervous"))
                return "worried";
            if (lower.Contains("frustrated") || lower.Contains("annoyed") || lower.Contains("confusing"))
                return "frustrated";
            if (lower.Contains("curious") || lower.Contains("wonder") || lower.Contains("how does"))
                return "curious";

            return "neutral";
        }
    }
}