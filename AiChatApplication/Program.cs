

using Microsoft.Extensions.AI;
using OllamaSharp;
using System.Diagnostics;

Uri uri = new Uri("http://localhost:11434");
string model = "qwen3:8b";
IChatClient chat = new OllamaApiClient(uri,model);
var systemMessage = new ChatMessage(ChatRole.Assistant, "You are an assistant");
List <string> questions = [];
ChatOptions c = new();
c.Temperature = (float) 0.99;
c.MaxOutputTokens = 1000;
//c.Seed = 3;
List<ChatMessage> cm= [systemMessage];

string input = "";
while (input.ToLower().Trim() != "end")
{
    input = "";
    input += Console.ReadLine();
    if(input.Trim().Length > 0 && input.ToLower().Trim() != "end")
    {
        questions.Add(input);
        ChatMessage cmi = new ChatMessage(ChatRole.User, input);
        cm.Add(cmi);
        var question = questions[questions.Count - 1];
        Console.WriteLine($"You: {question}");
        ChatResponse response = await AskAsync(cm,c);
        ChatMessage cmr = new ChatMessage(ChatRole.Assistant, response.Text);
        cm.Add(cmr);
        Console.WriteLine("Output token:" + " " + response.Usage.OutputTokenCount);
        Console.WriteLine("finish reason:" +" " + response.FinishReason);
    }
}
                async Task<ChatResponse> AskAsync (IEnumerable<ChatMessage> convo, ChatOptions chatoptions)
                {
                    List<ChatResponseUpdate> updates = new();
                    await foreach(ChatResponseUpdate cru in chat.GetStreamingResponseAsync(convo, chatoptions))
                    {
                        Console.Write(cru.Text);
                        updates.Add(cru);
                    }
                    Console.WriteLine("");
                    return updates.ToChatResponse();
                }