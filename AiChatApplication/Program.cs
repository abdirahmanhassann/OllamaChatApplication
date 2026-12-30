using System.Diagnostics;
using AiChatApplication;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
var builder = Host.CreateApplicationBuilder();

builder.Logging.AddFilter("Microsoft.Extensions.AI", LogLevel.Debug);

//Chat chat = new();
//await chat.StartChat();

EmbeddingClass embeddingClass = new();
await embeddingClass.EmbeddingClassMethod();