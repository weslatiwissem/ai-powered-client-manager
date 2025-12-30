using OpenAI.Chat;

namespace AiClientManager.Services
{
    public class OpenAiService
    {
        private readonly ChatClient _chatClient;

        public OpenAiService(IConfiguration config)
        {
            var apiKey = config["OpenAI:ApiKey"];
            _chatClient = new ChatClient("gpt-4o-mini", apiKey);
        }

        public async Task<(string priority, string summary, List<string> keywords)>
            AnalyzeClientAsync(string input)
        {
            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(
                    "You are an AI assistant that analyzes client notes and returns structured business insights."
                ),
                new UserChatMessage($"""
From the following client notes or CV:

"{input}"

Return the result in this EXACT format:
Priority: High | Medium | Low
Summary: short professional summary
Keywords: comma separated list
""")
            };

            var response = await _chatClient.CompleteChatAsync(messages);

            var content = response.Value.Content[0].Text;

            return ParseResponse(content);
        }

        private (string, string, List<string>) ParseResponse(string content)
        {
            string priority = "Medium";
            string summary = "";
            var keywords = new List<string>();

            var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                if (line.StartsWith("Priority:", StringComparison.OrdinalIgnoreCase))
                    priority = line.Replace("Priority:", "").Trim();

                else if (line.StartsWith("Summary:", StringComparison.OrdinalIgnoreCase))
                    summary = line.Replace("Summary:", "").Trim();

                else if (line.StartsWith("Keywords:", StringComparison.OrdinalIgnoreCase))
                    keywords = line.Replace("Keywords:", "")
                                   .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                   .Select(k => k.Trim())
                                   .ToList();
            }

            return (priority, summary, keywords);
        }
    }
}
