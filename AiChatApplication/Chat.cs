using AiChatApplication;
using System;
using System.Collections.Generic;
using System.Text;
using static AiChatApplication.Model.Model;

namespace AiChatApplication
{


    using Microsoft.Extensions.AI;
    using Newtonsoft.Json;
    using OllamaSharp;
    using System.Diagnostics;
    using System.Net.Sockets;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization;

    public class Chat
    {
        private Uri uri = new Uri("http://localhost:11434");
        private string model = "qwen3:8b";
        private ChatMessage systemMessage = new ChatMessage(ChatRole.Assistant, "You are a data analysis tool. you make sense of the data retrieved from the database to help answer the question that the user asked.The model its retrieving the data from only has permissions to run select statements, not inserts / updates.");
        private IChatClient chat;
        private List<string> questions = [];
        private ChatOptions c = new();
        private List<ChatMessage> cm;
        public Chat()
        {
            chat = new OllamaApiClient(uri, model);
            c.Temperature = (float) 0.9;
            c.MaxOutputTokens = 10000;
          //  c.Seed = 40;
            cm = [systemMessage];
        }

        public async Task StartChat()
        {
            string input = "";
            Processor processor = new();
            Invoice invoice = new();
            while (input.ToLower().Trim() != "end")
            {
                input = "";
                input += Console.ReadLine();
                if (input.Trim().Length > 0 && input.ToLower().Trim() != "end")
                {
                    DatabaseQuery databaseQuery = new();
                    Task<GenericResponseData> data = databaseQuery.GetData(input);
                    questions.Add(input);
                    ChatMessage cmi = new ChatMessage(ChatRole.User, input);
                    cm.Add(cmi);
                    var question = questions[questions.Count - 1];
                    if(string.IsNullOrEmpty(data.Result.error))
                    {                        
                        cmi = new ChatMessage(ChatRole.User, data.Result.response);
                        questions.Add(data.Result.response);
                        question = questions[questions.Count - 1];
                        cm.Add(cmi);

                        ChatResponse response = await AskAsync(cm, c);


                        ChatMessage cmr = new ChatMessage(ChatRole.Assistant, response.Text);
                        response = await AskAsync(cm, c);
                        cm.Add(cmr);
                        Console.WriteLine("Output token:" + " " + response.Usage.OutputTokenCount);
                        Console.WriteLine("finish reason:" + " " + response.FinishReason);
                    }
                    else
                    {
                        Console.WriteLine("Error");
                    }
                }
            }
            async Task<ChatResponse> AskAsync(IEnumerable<ChatMessage> convo, ChatOptions chatoptions)
            {
                List<ChatResponseUpdate> updates = new();
                await foreach (ChatResponseUpdate cru in chat.GetStreamingResponseAsync(convo, chatoptions))
                {
                    Console.Write(cru.Text);
                    updates.Add(cru);
                }
                Console.WriteLine("");
                return updates.ToChatResponse();
            }
        }
    }
}
