using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AuroraAI
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<ChatMessage> ChatMessages { get; set; }
        private readonly OllamaApiService _ollamaService;

        public MainWindow()
        {
            InitializeComponent();
            _ollamaService = new OllamaApiService();
            ChatMessages = new ObservableCollection<ChatMessage>();
            this.DataContext = this;

            // Add a welcome message
            ChatMessages.Add(new ChatMessage { Author = "AI", Content = "Hello! I am Aurora AI. How can I help you today?" });
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessageAsync();
        }

        private async void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !Keyboard.IsKeyDown(Key.LeftShift) && !Keyboard.IsKeyDown(Key.RightShift))
            {
                e.Handled = true;
                await SendMessageAsync();
            }
        }

        private async Task SendMessageAsync()
        {
            var userInput = UserInputTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(userInput))
            {
                return;
            }

            // Add user message to chat and clear input
            ChatMessages.Add(new ChatMessage { Author = "User", Content = userInput });
            UserInputTextBox.Clear();
            ScrollToBottom();

            // Add a thinking message
            var thinkingMessage = new ChatMessage { Author = "AI", Content = "Aurora is thinking..." };
            ChatMessages.Add(thinkingMessage);
            ScrollToBottom();

            // Get the conversation history
            var history = ChatMessages.Where(m => m != thinkingMessage).ToList();

            try
            {
                // Get response from AI
                var aiResponse = await _ollamaService.ChatAsync(new List<ChatMessage>(history));

                // Remove "thinking" message and add AI response
                ChatMessages.Remove(thinkingMessage);
                ChatMessages.Add(new ChatMessage { Author = "AI", Content = aiResponse });
                ScrollToBottom();
            }
            catch (System.Exception ex)
            {
                // Handle error and update UI
                ChatMessages.Remove(thinkingMessage);
                ChatMessages.Add(new ChatMessage { Author = "AI", Content = $"Sorry, an error occurred: {ex.Message}" });
                ScrollToBottom();
            }
        }

        private void ScrollToBottom()
        {
            if (ChatScrollViewer.Content is ItemsControl itemsControl && itemsControl.HasItems)
            {
                var lastItem = itemsControl.Items[itemsControl.Items.Count - 1];
                itemsControl.ScrollIntoView(lastItem);
            }
        }
    }
}
