// <copyright file="AiProviderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// A provider setup without its secrets: only whether a key is stored (Laravel "AiProviderConfigResource").
/// </summary>
/// <param name="Id">The setup.</param>
/// <param name="Provider">The provider.</param>
/// <param name="Label">The label.</param>
/// <param name="IsEnabled">True when the provider may be used.</param>
/// <param name="IsDefault">True when the provider is the first choice of the tenant.</param>
/// <param name="IsLocal">True when the provider runs inside the installation.</param>
/// <param name="Endpoint">The endpoint.</param>
/// <param name="Model">The model for the heavy tasks.</param>
/// <param name="LightModel">The model for the light tasks.</param>
/// <param name="EmbeddingModel">The embedding model.</param>
/// <param name="HasApiKey">True when an API key is stored.</param>
/// <param name="Extra">The options of the provider (Azure: deployment, API version), never the key.</param>
/// <param name="MaxDataClassification">The most sensitive data the provider may receive.</param>
/// <param name="PiiMaskingEnabled">True when personal data is masked before it is sent.</param>
/// <param name="LatencySlaMs">The latency the provider should meet, in milliseconds.</param>
/// <param name="MonthlyTokenBudget">The monthly token budget.</param>
/// <param name="RateLimitPerMinute">The calls allowed per minute.</param>
public sealed record AiProviderDto(
    Guid Id,
    string Provider,
    string? Label,
    bool IsEnabled,
    bool IsDefault,
    bool IsLocal,
    string? Endpoint,
    string? Model,
    string? LightModel,
    string? EmbeddingModel,
    bool HasApiKey,
    IReadOnlyDictionary<string, string> Extra,
    string MaxDataClassification,
    bool PiiMaskingEnabled,
    int? LatencySlaMs,
    long? MonthlyTokenBudget,
    int? RateLimitPerMinute);
