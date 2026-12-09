// <copyright file="AiProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// The model providers a tenant can choose (Laravel "AiProviderType"). Ollama runs inside the installation (zero egress);
/// the others are hosted and run on the tenant's own API key (bring your own key).
/// </summary>
public static class AiProviders
{
    /// <summary>The longest provider code.</summary>
    public const int MaxLength = 24;

    /// <summary>The local Ollama server.</summary>
    public const string Ollama = "ollama";

    /// <summary>OpenAI.</summary>
    public const string OpenAi = "openai";

    /// <summary>Anthropic.</summary>
    public const string Anthropic = "anthropic";

    /// <summary>Google Gemini.</summary>
    public const string Gemini = "gemini";

    /// <summary>Azure OpenAI.</summary>
    public const string AzureOpenAi = "azure_openai";

    /// <summary>Gets every provider, in the order of the Laravel enum.</summary>
    public static IReadOnlyList<string> All { get; } = [Ollama, OpenAi, Anthropic, Gemini, AzureOpenAi];

    /// <summary>Determines whether a value is a provider code.</summary>
    /// <param name="provider">The value.</param>
    /// <returns>True for a provider.</returns>
    public static bool IsKnown(string? provider) => provider is not null && All.Contains(provider, StringComparer.Ordinal);

    /// <summary>Determines whether a provider runs inside the installation.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns>True for the local provider.</returns>
    public static bool IsLocal(string? provider) => string.Equals(provider, Ollama, StringComparison.Ordinal);
}
