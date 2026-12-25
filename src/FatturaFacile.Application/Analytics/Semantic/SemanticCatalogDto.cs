// <copyright file="SemanticCatalogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The datasets and the options of the designer.</summary>
/// <param name="Datasets">The datasets.</param>
public sealed record SemanticCatalogDto(IReadOnlyList<SemanticDatasetDto> Datasets)
{
    /// <summary>Gets the options of the designer.</summary>
    public SemanticCatalogOptionsDto Options { get; } = new();
}
