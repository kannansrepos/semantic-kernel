
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;

var builder = Kernel.CreateBuilder();

var apiKey = Environment.GetEnvironmentVariable("GOOGLE_API_KEY")!;

builder.Services.AddGoogleAIEmbeddingGenerator(
    modelId: "embedding-001",
    apiKey: apiKey
    );
    
    var kernel = builder.Build();
    
    var embeddingGenerator = kernel.GetRequiredService<IEmbeddingGenerator<string,Embedding<float>>>();
    
    var note = "Physics class is at 9AM every Tuesday.";
    
    var embedding = await embeddingGenerator.GenerateAsync(note);
    
    Console.WriteLine("Embedding Vectors: ");
    
    Console.WriteLine(string.Join(",", embedding.Vector.ToArray().Take(7)));