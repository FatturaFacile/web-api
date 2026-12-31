// <copyright file="SemanticDatasetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>A dataset as the caller sees it.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The label.</param>
/// <param name="Description">The description.</param>
/// <param name="Module">The module.</param>
/// <param name="SupportsPeriod">Whether a period applies.</param>
/// <param name="PeriodDimension">The date dimension of the period.</param>
/// <param name="Dimensions">The dimensions.</param>
/// <param name="Measures">The measures.</param>
public sealed record SemanticDatasetDto(
    string Key,
    string Label,
    string Description,
    string Module,
    bool SupportsPeriod,
    string? PeriodDimension,
    IReadOnlyList<SemanticDimensionDto> Dimensions,
    IReadOnlyList<SemanticMeasureDto> Measures)
{
    /// <summary>Builds the description of a dataset.</summary>
    /// <param name="dataset">The dataset.</param>
    /// <returns>The description.</returns>
    public static SemanticDatasetDto From(SemanticDataset dataset)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        return new SemanticDatasetDto(
            dataset.Key,
            dataset.Label,
            dataset.Description,
            dataset.Module,
            dataset.PeriodDimension is not null,
            dataset.PeriodDimension,
            [
                .. dataset.Dimensions.Select(d => new SemanticDimensionDto(
                    d.Key,
                    d.Label,
                    d.Type,
                    SemanticFieldTypes.OperatorsOf(d.Type),
                    string.Equals(d.Type, SemanticFieldTypes.Date, StringComparison.Ordinal) ? SemanticFieldTypes.Granularities : [])),
            ],
            [.. dataset.Measures.Select(m => new SemanticMeasureDto(m.Key, m.Label, m.Unit))]);
    }
}
