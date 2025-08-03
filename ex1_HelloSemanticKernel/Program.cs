

using Microsoft.SemanticKernel;

var builder =Kernel.CreateBuilder();

var apiKey = Environment.GetEnvironmentVariable("GOOGLE_API_KEY")!;

builder.AddGoogleAIGeminiChatCompletion(
    apiKey: apiKey,
    modelId:"gemini-2.5-flash"
);

var kernel = builder.Build();

var result = await kernel.InvokePromptAsync("what is the PM of India?");

Console.WriteLine($"AI says: {result}");