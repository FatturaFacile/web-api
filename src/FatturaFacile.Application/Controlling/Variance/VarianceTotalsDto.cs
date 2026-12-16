// <copyright file="VarianceTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>The margins of all the groups.</summary>
/// <param name="ActualMargin">The actual margin.</param>
/// <param name="BudgetMargin">The budget margin.</param>
/// <param name="ForecastMargin">The forecast margin.</param>
/// <param name="PriorYearMargin">The margin of the previous year.</param>
/// <param name="EacMargin">The margin of the forecast year.</param>
public sealed record VarianceTotalsDto(decimal ActualMargin, decimal BudgetMargin, decimal ForecastMargin, decimal PriorYearMargin, decimal EacMargin);
