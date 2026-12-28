// <copyright file="SemanticDataset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>A dataset of the semantic layer: the only fields a report can name.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The English label.</param>
/// <param name="Description">The English description.</param>
/// <param name="Module">The module that must be readable.</param>
/// <param name="PeriodDimension">The date dimension a period applies to; <see langword="null"/> when it describes today.</param>
/// <param name="Dimensions">The dimensions.</param>
/// <param name="Measures">The measures.</param>
public sealed record SemanticDataset(
    string Key,
    string Label,
    string Description,
    string Module,
    string? PeriodDimension,
    IReadOnlyList<SemanticDimension> Dimensions,
    IReadOnlyList<SemanticMeasure> Measures)
{
    /// <summary>Finds a dimension.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The dimension, or <see langword="null"/>.</returns>
    public SemanticDimension? Dimension(string key) => Dimensions.FirstOrDefault(d => string.Equals(d.Key, key, StringComparison.Ordinal));

    /// <summary>Finds a measure.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The measure, or <see langword="null"/>.</returns>
    public SemanticMeasure? Measure(string key) => Measures.FirstOrDefault(m => string.Equals(m.Key, key, StringComparison.Ordinal));
}
