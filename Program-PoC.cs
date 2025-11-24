// using System;
// using System.IO;
// using Azure;
// using Azure.AI.OpenAI;
// using Microsoft.Extensions.AI;
// using Microsoft.Extensions.Configuration;

// var config = new ConfigurationBuilder()
//     .AddUserSecrets<Program>()
//     .Build();

// string endpoint = config["AzureOpenAI:Endpoint"] ?? throw new InvalidOperationException("Endpoint not found.");
// string key = config["AzureOpenAI:Key"] ?? throw new InvalidOperationException("Key not found.");
// string deploymentName = "gpt-4";

// IChatClient client = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key))
//     .GetChatClient(deploymentName)
//     .AsIChatClient();

// string text = File.ReadAllText("report.md");

// string summaryPrompt = $"""
// Summarize this text in one clear paragraph. Then give one practical recommendation based on it.

// Text:
// {text}
// """;

// ChatResponse response = await client.GetResponseAsync(
//     summaryPrompt,
//     new ChatOptions { Temperature = 0.1f }
// );

// Console.WriteLine(response.Text.Trim());