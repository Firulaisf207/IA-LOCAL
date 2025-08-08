using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AuroraAI
{
    // Used for sending requests to Ollama
    public class OllamaChatRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("messages")]
        public List<OllamaMessage> Messages { get; set; }

        [JsonPropertyName("stream")]
        public bool Stream { get; set; } = false;
    }

    // Represents a single message in the conversation
    public class OllamaMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("content")]
        public string Content { get; set; }
    }

    // Used for receiving responses from Ollama
    public class OllamaChatResponse
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }

        [JsonPropertyName("message")]
        public OllamaMessage Message { get; set; }

        [JsonPropertyName("done")]
        public bool Done { get; set; }
    }
}
