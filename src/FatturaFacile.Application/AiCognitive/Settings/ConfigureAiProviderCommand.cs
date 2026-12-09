// <copyright file="ConfigureAiProviderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// Configures one provider of the tenant (Laravel "ConfigureAiProviderCommand"): local Ollama, or a hosted provider on the API key
/// of the tenant (stored encrypted). The call replaces the setup: a field that is not sent is cleared, except the API key, which
/// is kept when none is sent.
/// </summary>
/// <param name="Provider">The provider, one of the AI providers.</param>
public sealed record ConfigureAiProviderCommand(string Provider) : ICommand<AiProviderDto>, ITransactionalRequest
{
    /// <summary>Gets a value indicating whether the provider may be used (required).</summary>
    public Optional<bool?> IsEnabled { get; init; }

    /// <summary>Gets a value indicating whether the provider is the first choice of the tenant.</summary>
    public Optional<bool?> IsDefault { get; init; }

    /// <summary>Gets the label.</summary>
    public Optional<string?> Label { get; init; }

    /// <summary>Gets the endpoint.</summary>
    public Optional<string?> Endpoint { get; init; }

    /// <summary>Gets the model for the heavy tasks.</summary>
    public Optional<string?> Model { get; init; }

    /// <summary>Gets the model for the light tasks.</summary>
    public Optional<string?> LightModel { get; init; }

    /// <summary>Gets the embedding model.</summary>
    public Optional<string?> EmbeddingModel { get; init; }

    /// <summary>Gets the API key of the tenant.</summary>
    public Optional<string?> ApiKey { get; init; }

    /// <summary>Gets the options of the provider ("deployment", "embedding_deployment", "api_version"), without the blank ones.</summary>
    public Optional<IReadOnlyDictionary<string, string>?> Extra { get; init; }

    /// <summary>Gets the most sensitive data the provider may receive (required).</summary>
    public Optional<string?> MaxDataClassification { get; init; }

    /// <summary>Gets a value indicating whether personal data is masked before it is sent (required).</summary>
    public Optional<bool?> PiiMaskingEnabled { get; init; }

    /// <summary>Gets the latency the provider should meet, in milliseconds.</summary>
    public Optional<int?> LatencySlaMs { get; init; }

    /// <summary>Gets the monthly token budget.</summary>
    public Optional<decimal?> MonthlyTokenBudget { get; init; }

    /// <summary>Gets the calls allowed per minute.</summary>
    public Optional<int?> RateLimitPerMinute { get; init; }
}
