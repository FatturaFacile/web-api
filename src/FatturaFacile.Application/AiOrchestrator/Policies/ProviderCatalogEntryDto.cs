// <copyright file="ProviderCatalogEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.AiOrchestrator.Policies;

/// <summary>
/// What the console needs to know about a provider: what it requires and the model identifiers to suggest.
/// </summary>
/// <param name="Provider">The provider.</param>
/// <param name="IsLocal">Whether the provider runs on the premises.</param>
/// <param name="RequiresApiKey">Whether the provider needs an API key.</param>
/// <param name="SupportsEmbeddings">Whether the provider has an embedding model.</param>
/// <param name="DefaultEndpoint">The endpoint used when the policy sets none (serialised as "default_base_url").</param>
/// <param name="ModelPresets">The model identifiers to suggest.</param>
public sealed record ProviderCatalogEntryDto(
    string Provider,
    bool IsLocal,
    bool RequiresApiKey,
    bool SupportsEmbeddings,
    [property: JsonPropertyName("default_base_url")] string DefaultEndpoint,
    IReadOnlyList<string> ModelPresets);
