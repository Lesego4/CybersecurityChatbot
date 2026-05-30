using System;
using System.Speech.Synthesis;

namespace CybersecurityChatbot.Services
{
    public class VoiceService
    {
        private SpeechSynthesizer _synthesizer;

        public VoiceService()
        {
            try
            {
                _synthesizer = new SpeechSynthesizer();
                _synthesizer.SetOutputToDefaultAudioDevice();
                _synthesizer.Rate = 0;  // Normal speed
                _synthesizer.Volume = 100;  // Full volume
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Speech init error: {ex.Message}");
            }
        }

        public void Speak(string text)
        {
            try
            {
                if (_synthesizer != null)
                {
                    // Remove special characters for cleaner speech
                    string cleanText = System.Text.RegularExpressions.Regex.Replace(text, @"[^\w\s\.\,\!\?]", "");
                    _synthesizer.SpeakAsync(cleanText);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Speech error: {ex.Message}");
            }
        }
    }
}