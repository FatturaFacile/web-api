// <copyright file="SlottingSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// The totals of a slotting analysis.
/// </summary>
/// <param name="AnalysedItems">The stocked items analysed.</param>
/// <param name="Recommendations">The recommendations created.</param>
/// <param name="WithoutFreeBin">The items that need a move but found no free bin of the target type.</param>
/// <param name="PeriodDays">The days of picks analysed.</param>
public sealed record SlottingSummaryDto(int AnalysedItems, int Recommendations, int WithoutFreeBin, int PeriodDays);
