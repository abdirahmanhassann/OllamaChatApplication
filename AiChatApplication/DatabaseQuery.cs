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

    public class DatabaseQuery
    {
        private Uri uri = new Uri("http://localhost:11434");
        private string model = "qwen3:8b";
        private ChatMessage systemMessage = new ChatMessage(ChatRole.Assistant, "You are a data analysis tool. you retrieve data from the database and return the requested information to the user. The database has one table: invoice. Heres the schema: Id,Date,Costcentre,Description,SupplierName,PaymentNumber,Amount. I use sql server. respond with the t sql query in string format. Dont add quotation marks before/after the query. remember, you only have permissions to run select statements, not inserts.");
        private IChatClient chat;
        private List<string> questions = [];
        private ChatOptions c = new();
        private List<ChatMessage> cm;
        public DatabaseQuery()
        {
            chat = new OllamaApiClient(uri, model);
            c.Temperature = (float)0.09;
            c.MaxOutputTokens = 10000;
            //  c.Seed = 40;
            cm = [systemMessage];
        }

        public async Task<GenericResponseData> GetData(string input)
        {

            Processor processor = new();
            Invoice invoice = new();
            GenericResponseData jsonResponse = new();  
                if (input.Trim().Length > 0 && input.ToLower().Trim() != "end")
                {
                    questions.Add(input);
                    ChatMessage cmi = new ChatMessage(ChatRole.User, input);
                    cm.Add(cmi);
                    var question = questions[questions.Count - 1];
                    ChatResponse response = await AskAsync(cm, c);
                    ChatMessage cmr = new ChatMessage(ChatRole.Assistant, response.Text);
                    try
                    {
                       jsonResponse.response = processor.GetProcurementData(response.Text);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        jsonResponse.error = e.Message;
                    }
                    cm.Add(cmr);
                    Console.WriteLine("Output token:" + " " + response?.Usage?.OutputTokenCount);
                    Console.WriteLine("finish reason:" + " " + response?.FinishReason);
                    input = "end";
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
            return jsonResponse;
        }
    }
}
