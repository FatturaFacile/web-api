// <copyright file="LlmProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The model providers behind the sovereign router (Laravel "LlmProvider").
/// </summary>
public static class LlmProviders
{
    /// <summary>Ollama on the infrastructure of the company.</summary>
    public const string Ollama = "ollama";

    /// <summary>vLLM on the infrastructure of the company.</summary>
    public const string Vllm = "vllm";

    /// <summary>Azure OpenAI in the Swiss north region.</summary>
    public const string AzureOpenAiChNorth = "azure_openai_ch_north";

    /// <summary>Vertex AI in the EU.</summary>
    public const string VertexAiEu = "vertex_ai_eu";

    /// <summary>Anthropic in the EU.</summary>
    public const string AnthropicEu = "anthropic_eu";

    /// <summary>OpenAI with zero data retention.</summary>
    public const string OpenAiZdr = "openai_zdr";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 32;

    /// <summary>Gets every provider.</summary>
    public static IReadOnlyList<string> All { get; } = [Ollama, Vllm, AzureOpenAiChNorth, VertexAiEu, AnthropicEu, OpenAiZdr];

    /// <summary>Determines whether the models of a provider run on the infrastructure of the company (on premise).</summary>
    /// <param name="provider">The provider.</param>
    /// <returns>True for Ollama and vLLM.</returns>
    public static bool IsLocal(string? provider) => string.Equals(provider, Ollama, StringComparison.Ordinal) || string.Equals(provider, Vllm, StringComparison.Ordinal);

    /// <summary>Gets the region a provider runs in unless the rule says otherwise.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns>The region.</returns>
    public static string DefaultRegion(string? provider) => provider switch
    {
        VertexAiEu or AnthropicEu => RegionCodes.Eu,
        OpenAiZdr => RegionCodes.Us,
        _ => RegionCodes.Ch,
    };
}
