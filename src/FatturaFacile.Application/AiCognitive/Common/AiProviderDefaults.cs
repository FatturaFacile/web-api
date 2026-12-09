// <copyright file="AiProviderDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The defaults of every provider (Laravel "config/ai_cognitive.php"): the official endpoint and the models. Azure OpenAI has none,
/// because the resource of the tenant is the endpoint.
/// </summary>
public static class AiProviderDefaults
{
    /// <summary>Gets the defaults of every provider, in the order of <see cref="AiProviders.All"/>.</summary>
    public static IReadOnlyList<AiProviderDefault> All { get; } =
    [
        new(AiProviders.Ollama, IsLocal: true, "http://localhost:11434", "llama3.3", "mistral-nemo", "nomic-embed-text"),
        new(AiProviders.OpenAi, IsLocal: false, "https://api.openai.com/v1", "gpt-4o", "gpt-4o-mini", "text-embedding-3-small"),
        new(AiProviders.Anthropic, IsLocal: false, "https://api.anthropic.com", "claude-sonnet-5-5", "claude-haiku-5-5", EmbeddingModel: null),
        new(AiProviders.Gemini, IsLocal: false, "https://generativelanguage.googleapis.com/v1beta", "gemini-1.5-pro", "gemini-1.5-flash", "text-embedding-004"),
        new(AiProviders.AzureOpenAi, IsLocal: false, Endpoint: null, Model: null, LightModel: null, EmbeddingModel: null),
    ];
}
