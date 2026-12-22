// <copyright file="IntrastatPeriodicityAdviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>The periodicity a company should use for the declarations of its sales from a quarter on.</summary>
/// <param name="Year">The year of the quarter.</param>
/// <param name="Quarter">The quarter.</param>
/// <param name="RecommendedPeriodicity">"T" when the sales stayed below the threshold in each of the four quarters before, otherwise "M".</param>
/// <param name="ThresholdEur">The amount of a quarter from which the declarations have to be monthly.</param>
/// <param name="Reason">"below_threshold", or "threshold_exceeded" when a quarter reached the threshold.</param>
/// <param name="Quarters">The four quarters before, oldest first.</param>
public sealed record IntrastatPeriodicityAdviceDto(
    int Year,
    int Quarter,
    string RecommendedPeriodicity,
    long ThresholdEur,
    string Reason,
    IReadOnlyList<IntrastatQuarterTotalDto> Quarters);
