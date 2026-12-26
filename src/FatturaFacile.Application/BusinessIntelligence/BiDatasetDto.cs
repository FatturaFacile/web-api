// <copyright file="BiDatasetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A dataset of the semantic layer with the calculated measures of the company.</summary>
/// <param name="Key">The dataset key.</param>
/// <param name="Label">The localized name.</param>
/// <param name="Description">The localized description.</param>
/// <param name="Module">The module whose data it reads.</param>
/// <param name="SupportsPeriod">Whether a period can be chosen.</param>
/// <param name="PeriodDimension">The date dimension the period applies to.</param>
/// <param name="Dimensions">The dimensions.</param>
/// <param name="Measures">The base measures.</param>
/// <param name="CalculatedMeasures">The calculated measures the caller can read.</param>
public sealed record BiDatasetDto(
    string Key,
    string Label,
    string Description,
    string Module,
    bool SupportsPeriod,
    string? PeriodDimension,
    IReadOnlyList<SemanticDimensionDto> Dimensions,
    IReadOnlyList<SemanticMeasureDto> Measures,
    IReadOnlyList<BiDatasetMeasureDto> CalculatedMeasures);
