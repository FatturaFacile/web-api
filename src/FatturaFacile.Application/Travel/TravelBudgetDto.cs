// <copyright file="TravelBudgetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>The plan of a trip against what the company owes for it.</summary>
/// <param name="Currency">The currency of the trip.</param>
/// <param name="Estimated">The estimated budget.</param>
/// <param name="BookedItinerary">The booked cost of the legs that are not cancelled.</param>
/// <param name="BookedByType">The booked cost by leg type.</param>
/// <param name="Actual">What the company owes for the trip (per diem, mileage, approved expenses).</param>
/// <param name="Variance">The actual minus the estimated budget.</param>
/// <param name="UtilizationPercent">The share of the budget used, or null without a budget.</param>
/// <param name="WithinBudget">True when the actual does not exceed the budget.</param>
public sealed record TravelBudgetDto(
    string Currency,
    decimal Estimated,
    decimal BookedItinerary,
    IReadOnlyDictionary<string, decimal> BookedByType,
    decimal Actual,
    decimal Variance,
    decimal? UtilizationPercent,
    bool WithinBudget);
