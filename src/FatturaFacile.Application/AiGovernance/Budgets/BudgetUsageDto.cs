// <copyright file="BudgetUsageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// The consumption of a budget in a billing period (Laravel "TokenConsumptionBudgetService::usage").
/// </summary>
/// <param name="Tokens">The tokens consumed.</param>
/// <param name="Cost">The estimated cost in the currency of the budget.</param>
/// <param name="TokenPercent">The share of the token limit consumed, or null without a token limit.</param>
/// <param name="CostPercent">The share of the cost limit consumed, or null without a cost limit.</param>
/// <param name="Percent">The higher of the two shares.</param>
/// <param name="State">"ok", "warning" (the alert threshold is reached) or "exceeded".</param>
public sealed record BudgetUsageDto(long Tokens, decimal Cost, decimal? TokenPercent, decimal? CostPercent, decimal Percent, string State);
