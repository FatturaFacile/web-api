// <copyright file="AssistantCatalogueEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Assistant.Dtos;

/// <summary>
/// A catalogue query entry exposed by GET /api/v1/assistant/catalogue.
/// </summary>
public sealed record AssistantCatalogueEntryDto
{
    /// <summary>
    /// Gets the stable query key.
    /// </summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>
    /// Gets the human-readable description.
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// Gets the declared integer parameter rules keyed by parameter name.
    /// </summary>
    public IReadOnlyDictionary<string, CatalogueParameterRule> Parameters { get; init; } =
        new Dictionary<string, CatalogueParameterRule>(StringComparer.Ordinal);
}
