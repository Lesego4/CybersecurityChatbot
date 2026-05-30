using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using CybersecurityChatbot.Services;

namespace CybersecurityChatbot
{
    public partial class MainWindow : Window
    {
        private Chatbot _chatbot;

        public MainWindow()
        {
            InitializeComponent();
            _chatbot = new Chatbot();

            AddBotMessage("Hello! I'm your Cybersecurity Assistant!\n\n" +
                         "I can help you with:\n" +
                         "• Password Security\n" +
                         "• Scam Detection\n" +
                         "• Privacy Protection\n\n" +
                         "What would you like to learn about?");
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessUserInput();
        }

        private void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ProcessUserInput();
            }
        }

        private void VoiceButton_Click(object sender, RoutedEventArgs e)
        {
            AddBotMessage("Try typing: password, scam, or privacy for tips!");
        }

        private void ProcessUserInput()
        {
            string userInput = UserInputTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(userInput))
                return;

            AddUserMessage(userInput);
            UserInputTextBox.Clear();

            string response = _chatbot.ProcessInput(userInput);
            AddBotMessage(response);

            ChatScrollViewer.ScrollToBottom();
        }

        private void AddUserMessage(string message)
        {
            Border border = new Border();
            border.Background = new SolidColorBrush(Color.FromRgb(108, 92, 231));
            border.CornerRadius = new CornerRadius(15, 15, 5, 15);
            border.Padding = new Thickness(12, 8, 12, 8);  // Fixed: 4 numbers
            border.Margin = new Thickness(60, 5, 10, 5);   // Fixed: 4 numbers

            TextBlock text = new TextBlock();
            text.Text = $"You: {message}";
            text.TextWrapping = TextWrapping.Wrap;
            text.Foreground = Brushes.White;
            text.FontSize = 13;

            border.Child = text;
            ChatMessagesPanel.Children.Add(border);
        }

        private void AddBotMessage(string message)
        {
            Border border = new Border();
            border.Background = new SolidColorBrush(Color.FromRgb(61, 61, 84));
            border.CornerRadius = new CornerRadius(15, 15, 15, 5);
            border.Padding = new Thickness(12, 8, 12, 8);  // Fixed: 4 numbers
            border.Margin = new Thickness(10, 5, 60, 5);   // Fixed: 4 numbers

            StackPanel panel = new StackPanel();

            TextBlock name = new TextBlock();
            name.Text = "CyberGuard:";
            name.FontWeight = FontWeights.Bold;
            name.Foreground = new SolidColorBrush(Color.FromRgb(108, 92, 231));
            name.FontSize = 12;

            TextBlock text = new TextBlock();
            text.Text = message;
            text.TextWrapping = TextWrapping.Wrap;
            text.Foreground = Brushes.White;
            text.FontSize = 13;

            panel.Children.Add(name);
            panel.Children.Add(text);
            border.Child = panel;
            ChatMessagesPanel.Children.Add(border);
        }
    }
}