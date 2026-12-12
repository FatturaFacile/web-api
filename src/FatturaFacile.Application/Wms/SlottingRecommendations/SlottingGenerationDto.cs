// <copyright file="SlottingGenerationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// The outcome of a slotting analysis: its totals and the recommendations it created.
/// </summary>
/// <param name="Summary">The totals.</param>
/// <param name="Recommendations">The new pending recommendations.</param>
public sealed record SlottingGenerationDto(SlottingSummaryDto Summary, IReadOnlyList<SlottingRecommendationDto> Recommendations);
