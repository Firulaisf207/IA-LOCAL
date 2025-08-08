using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AuroraAI
{
    public class OllamaApiService
    {
        // Make the model name easily changeable here
        private const string ModelName = "gemma:2b";
        private const string OllamaApiUrl = "http://localhost:11434/api/chat";

        private readonly HttpClient _httpClient;

        public OllamaApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> ChatAsync(List<ChatMessage> history)
        {
            try
            {
                var ollamaMessages = history.Select(m => new OllamaMessage
                {
                    Role = m.Author == "User" ? "user" : "assistant",
                    Content = m.Content
                }).ToList();

                var request = new OllamaChatRequest
                {
                    Model = ModelName,
                    Messages = ollamaMessages
                };

                var jsonRequest = JsonSerializer.Serialize(request);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(OllamaApiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var ollamaResponse = JsonSerializer.Deserialize<OllamaChatResponse>(jsonResponse);
                    return ollamaResponse?.Message?.Content ?? "No response content.";
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return $"Error: {response.StatusCode}. {errorContent}";
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions like network errors or Ollama not running
                return $"An error occurred: {ex.Message}. Please ensure Ollama is running.";
            }
        }
    }
}
