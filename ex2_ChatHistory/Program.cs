using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;


var builder = Kernel.CreateBuilder();

var apiKey = Environment.GetEnvironmentVariable("GOOGLE_API_KEY")!;

builder.AddGoogleAIGeminiChatCompletion(
    modelId: "gemini-2.5-flash",
    apiKey: apiKey
    );
    
    var kernel = builder.Build();
    
    var chatCompletion = kernel.GetRequiredService<IChatCompletionService>();


    var chatHistory = new ChatHistory();

    while (true)
    {
        Console.WriteLine("Enter your Prompt: ");
        var prompt = Console.ReadLine();
        if (prompt == "exit")
        {
            break;
        }
        chatHistory.AddUserMessage(prompt!);

        var reply = await chatCompletion.GetChatMessageContentAsync(chatHistory);
        
        chatHistory.AddAssistantMessage(reply.Content!);
        
        Console.WriteLine($"Ai says: {reply.Content}");

    }