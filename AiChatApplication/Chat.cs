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
    using System.Text.Json.Serialization;

    public class Chat
    {
        private Uri uri = new Uri("http://localhost:11434");
        private string model = "qwen3:8b";
        private ChatMessage systemMessage = new ChatMessage(ChatRole.Assistant, "You are a data entry tool, your job is to grab data from user requests and insert it into this json structure: \t\tpublic class Invoice\r\n\t\t{\r\n\t\t\tpublic int? Id;\r\n\t\t\tpublic DateTime Date;\r\n\t\t\tpublic string CostCentre;\r\n\t\t\tpublic string Description;\r\n\t\t\tpublic string SupplierName;\r\n\t\t\tpublic int PaymentNumber;\r\n\t\t\tpublic decimal Amount;\r\n\r\n\t\t}, if user enters valid data, only respond with the json. nothing else, if user doesnt enter SQL valid data, only respond with error");
        private IChatClient chat;
        private List<string> questions = [];
        private ChatOptions c = new();
        private List<ChatMessage> cm;
        public Chat()
        {
            chat = new OllamaApiClient(uri, model);
            c.Temperature = (float) 0.99;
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
                    questions.Add(input);
                    ChatMessage cmi = new ChatMessage(ChatRole.User, input);
                    cm.Add(cmi);
                    var question = questions[questions.Count - 1];
                    Console.WriteLine($"You: {question}");

                    ChatResponse response = await AskAsync(cm, c);


                    ChatMessage cmr = new ChatMessage(ChatRole.Assistant, response.Text);
                    if(response.Text != "error")
                    {
                        try
                        {
                             invoice = System.Text.Json.JsonSerializer.Deserialize<Invoice>(
                                response.Text,
                                new System.Text.Json.JsonSerializerOptions { IncludeFields = true, PropertyNameCaseInsensitive = true })!;
                            processor.InsertProcurementRequest(invoice);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.InnerException);
                        }
                    }
                    cm.Add(cmr);
                    Console.WriteLine("Output token:" + " " + response.Usage.OutputTokenCount);
                    Console.WriteLine("finish reason:" + " " + response.FinishReason);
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
