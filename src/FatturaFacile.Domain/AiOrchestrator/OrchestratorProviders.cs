// <copyright file="OrchestratorProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiOrchestrator;

/// <summary>
/// The model providers the orchestrator can route to (Laravel "AiProvider" of the orchestrator). The values are the technical
/// names of the vendors and are stored as they are.
/// </summary>
public static class OrchestratorProviders
{
    /// <summary>The longest provider name.</summary>
    public const int MaxLength = 40;

    /// <summary>Google Gemini.</summary>
    public const string GoogleGemini = "GoogleGemini";

    /// <summary>OpenAI.</summary>
    public const string OpenAi = "OpenAi";

    /// <summary>GitHub Copilot models.</summary>
    public const string GitHubCopilotModels = "GitHubCopilotModels";

    /// <summary>Anthropic Claude.</summary>
    public const string AnthropicClaude = "AnthropicClaude";

    /// <summary>A local Ollama server.</summary>
    public const string LocalOllama = "LocalOllama";

    /// <summary>A local vLLM server.</summary>
    public const string LocalVllm = "LocalVllm";

    /// <summary>Gets every provider, in the order of the Laravel enum.</summary>
    public static IReadOnlyList<string> All { get; } = [GoogleGemini, OpenAi, GitHubCopilotModels, AnthropicClaude, LocalOllama, LocalVllm];

    /// <summary>Determines whether a value is a provider.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a provider.</returns>
    public static bool IsKnown(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>Determines whether a provider runs on the premises of the company.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns><see langword="true"/> for Ollama and vLLM.</returns>
    public static bool IsLocal(string provider) =>
        string.Equals(provider, LocalOllama, StringComparison.Ordinal) || string.Equals(provider, LocalVllm, StringComparison.Ordinal);

    /// <summary>Determines whether a provider is a hosted service.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns><see langword="true"/> unless the provider is local.</returns>
    public static bool IsCloud(string provider) => !IsLocal(provider);

    /// <summary>Determines whether a provider needs an API key: every hosted provider does.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns><see langword="true"/> for a hosted provider.</returns>
    public static bool RequiresApiKey(string provider) => IsCloud(provider);

    /// <summary>Determines whether a provider has an embedding model: every provider but Claude.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns><see langword="true"/> when embeddings are served.</returns>
    public static bool SupportsEmbeddings(string provider) => !string.Equals(provider, AnthropicClaude, StringComparison.Ordinal);

    /// <summary>Gets the endpoint used when a policy sets none.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns>The base address.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The provider is unknown.</exception>
    public static string DefaultEndpoint(string provider) => provider switch
    {
        GoogleGemini => "https://generativelanguage.googleapis.com",
        OpenAi => "https://api.openai.com/v1",
        GitHubCopilotModels => "https://models.github.ai/inference",
        AnthropicClaude => "https://api.anthropic.com",
        LocalOllama => "http://localhost:11434",
        LocalVllm => "http://localhost:8000",
        _ => throw new ArgumentOutOfRangeException(nameof(provider), provider, "Unknown AI provider."),
    };
}
