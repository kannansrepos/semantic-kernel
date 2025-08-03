# 🧠 Semantic Kernel + .NET Integration

[![License](https://img.shields.io/github/license/microsoft/semantic-kernel)](https://github.com/microsoft/semantic-kernel/blob/main/LICENSE)
[![NuGet](https://img.shields.io/nuget/v/Microsoft.SemanticKernel)](https://www.nuget.org/packages/Microsoft.SemanticKernel/)
[![Build](https://img.shields.io/github/actions/workflow/status/microsoft/semantic-kernel/dotnet.yml?branch=main)](https://github.com/microsoft/semantic-kernel/actions)

A .NET project demonstrating how to integrate the **Microsoft Semantic Kernel** SDK with real-world use cases using LLMs (OpenAI, Azure OpenAI, Google Gemini, etc.), embeddings, memory, and intelligent task orchestration.

---

## 🚀 What is Semantic Kernel?

**Semantic Kernel** is a lightweight, open-source SDK by Microsoft designed to connect **AI models** (like GPT-4, Gemini, and others) with traditional code.

It blends **natural language prompts**, **C# functions**, and **pluggable memory** to help developers create intelligent, context-aware applications using the best of both AI and .NET.

---

## ✨ Features

- ✅ **Hybrid AI + Code Workflows**: Mix semantic prompts and native functions.
- 🧠 **Memory Storage**: Use Redis, Qdrant, or Azure Cognitive Search for long-term vector memory.
- 🔗 **Planner**: Dynamically compose actions to meet high-level goals.
- 📦 **Skills & Plugins**: Modular and reusable C#/prompt-based capabilities.
- 🤖 **Multi-provider LLM Support**: OpenAI, Azure OpenAI, Google Gemini, Hugging Face, etc.
- 🧩 **Embeddings & Context Awareness**: Generate semantic vectors and reason about prior knowledge.

---

## 🧪 Sample Usage

```csharp
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel;
using Microsoft.Extensions.DependencyInjection;

var builder = Kernel.CreateBuilder();

builder.Services.AddOpenAIEmbeddingGeneration("embedding", options =>
{
    options.ApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")!;
    options.Model = "text-embedding-3-small";
});

var kernel = builder.Build();

var generator = kernel.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>();

var embedding = await generator.GenerateAsync("Physics class is at 9 AM every Tuesday.");

Console.WriteLine(string.Join(", ", embedding.Vector.Take(5)) + " ...");
```

## 📚 Use Cases

- 🧠 AI chat assistants with memory
- 📄 Document summarization and question-answering
- 🧪 Test case generation and planning
- 📅 Calendar & workflow orchestration
- 🧭 Goal-based autonomous agents

---

## 🔍 Comparisons

| Feature                 | Semantic Kernel   | LangChain (Python) | LlamaIndex |
| ----------------------- | ----------------- | ------------------ | ---------- |
| Language Support        | ✅ .NET / C#      | ✅ Python          | ✅ Python  |
| Native Code Integration | ✅ Strong         | ⚠️ Weak            | ❌ None    |
| Planner / Reasoning     | ✅ Built-in       | ⚠️ Optional        | ❌ No      |
| Embeddings & Memory     | ✅ Pluggable      | ✅ Yes             | ✅ Yes     |
| Plugin System           | ✅ Modular Skills | ⚠️ Partial         | ❌ No      |

---

## 📦 Dependencies

- [.NET 8 / .NET 7](https://dotnet.microsoft.com/)
- `Microsoft.SemanticKernel`
- `Microsoft.Extensions.AI.OpenAI`
- _(Optional)_ `Microsoft.Extensions.AI.Google`

---

## 🧠 Learn More

- 📘 [Official Docs](https://aka.ms/SK-Docs)
- 💬 [Discord Community](https://aka.ms/SKDiscord)
- 🧪 [Examples and Samples](https://github.com/microsoft/semantic-kernel/tree/main/samples)
- 📹 [Semantic Kernel YouTube Playlist](https://www.youtube.com/playlist?list=PLlrxD0HtieHg1qUqYB_4z5RUoA1wXDB-3)

---

## 🙌 Contributing

Found a bug or have an idea? Feel free to open issues or pull requests.

---

## 📝 License

This project uses the [MIT License](LICENSE).
