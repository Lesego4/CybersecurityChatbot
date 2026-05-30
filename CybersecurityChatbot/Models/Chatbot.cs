using System;
using System.Collections.Generic;

namespace CybersecurityChatbot
{
    public class Chatbot
    {
        private Dictionary<string, List<string>> _responses;
        private Dictionary<string, string> _userMemory;
        private string _currentTopic = "";
        private Random _random;

        public Chatbot()
        {
            _responses = new Dictionary<string, List<string>>();
            _userMemory = new Dictionary<string, string>();
            _random = new Random();

            _responses["password"] = new List<string>
            {
                "Use 12+ characters with numbers and symbols!",
                "Never reuse passwords across accounts!",
                "Use a password manager!",
                "Enable two-factor authentication!"
            };

            _responses["scam"] = new List<string>
            {
                "Never click suspicious links!",
                "Scammers create urgency - be careful!",
                "Verify contacts through official channels!",
                "Don't share personal info with strangers!"
            };

            _responses["privacy"] = new List<string>
            {
                "Review your social media privacy settings!",
                "Use a VPN on public Wi-Fi!",
                "Clear your browser cookies regularly!",
                "Cover your webcam when not in use!"
            };
        }

        public string ProcessInput(string input)
        {
            string lower = input.ToLower();

            // ===== NAME MEMORY - IMPROVED =====
            // Check for "my name is" pattern
            if (lower.Contains("my name is"))
            {
                int idx = lower.IndexOf("my name is") + 10;
                if (idx < input.Length)
                {
                    string remaining = input.Substring(idx).Trim();
                    string name = remaining.Split(' ')[0];

                    // Clean up name (remove punctuation)
                    name = name.Trim('.', ',', '!', '?');

                    if (name.Length > 1)
                    {
                        _userMemory["name"] = name;
                        return $"Nice to meet you, {name}! How can I help you stay safe online?";
                    }
                }
            }

            // Also check for "i am" pattern
            if (lower.Contains("i am ") && !lower.Contains("i am worried"))
            {
                int idx = lower.IndexOf("i am ") + 5;
                if (idx < input.Length)
                {
                    string remaining = input.Substring(idx).Trim();
                    string name = remaining.Split(' ')[0];
                    name = name.Trim('.', ',', '!', '?');

                    if (name.Length > 1 && !name.Contains("worried") && !name.Contains("scared"))
                    {
                        _userMemory["name"] = name;
                        return $"Hello {name}! How can I help you with cybersecurity today?";
                    }
                }
            }

            // ===== FOLLOW-UP =====
            if (lower.Contains("tell me more") || lower.Contains("another") || lower.Contains("more tips"))
            {
                if (_currentTopic != "")
                {
                    return GetRandomResponse(_currentTopic);
                }
                return "What topic would you like to learn more about? Try asking about passwords, scams, or privacy!";
            }

            // ===== SENTIMENT DETECTION =====
            if (lower.Contains("worried") || lower.Contains("scared") || lower.Contains("nervous") || lower.Contains("concerned"))
            {
                string topicResponse = GetResponseByKeyword(lower);
                return "I understand your concern. Don't worry - let me help you stay safe online!\n\n" + topicResponse;
            }

            // ===== KEYWORD RECOGNITION =====
            string response = GetResponseByKeyword(lower);

            // ===== PERSONALIZE WITH NAME =====
            if (_userMemory.ContainsKey("name") && _random.Next(2) == 0)  // 50% chance to use name
            {
                string userName = _userMemory["name"];
                response = $"{userName}, {response.ToLower()}";
                response = char.ToUpper(response[0]) + response.Substring(1);
            }

            return response;
        }

        private string GetResponseByKeyword(string lower)
        {
            if (lower.Contains("password") || lower.Contains("passphrase"))
            {
                _currentTopic = "password";
                return GetRandomResponse("password");
            }

            if (lower.Contains("scam") || lower.Contains("scams"))
            {
                _currentTopic = "scam";
                return GetRandomResponse("scam");
            }

            if (lower.Contains("privacy") || lower.Contains("private"))
            {
                _currentTopic = "privacy";
                return GetRandomResponse("privacy");
            }

            return "I'm not sure I understand. Try asking about passwords, scams, or privacy protection!";
        }

        private string GetRandomResponse(string topic)
        {
            if (_responses.ContainsKey(topic))
            {
                List<string> responses = _responses[topic];
                int index = _random.Next(responses.Count);
                string response = responses[index];

                // Add emoji based on topic
                if (topic == "password") response = "🔑 " + response;
                else if (topic == "scam") response = "🚨 " + response;
                else if (topic == "privacy") response = "🔒 " + response;

                return response;
            }
            return "Let me help you with cybersecurity topics!";
        }
    }
}