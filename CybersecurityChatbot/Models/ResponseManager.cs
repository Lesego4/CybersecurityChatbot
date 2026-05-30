using System;
using System.Collections.Generic;

namespace CybersecurityChatbot.Models
{
    public class ResponseManager
    {
        private Random _random = new Random();

        public string GetRandomResponse(List<string> responses)
        {
            if (responses == null || responses.Count == 0)
                return "I'm not sure how to help with that.";
            return responses[_random.Next(responses.Count)];
        }
    }
}