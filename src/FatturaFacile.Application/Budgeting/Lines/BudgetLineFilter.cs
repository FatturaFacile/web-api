// <copyright file="BudgetLineFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>The filters of the list of lines, as sent in the query string.</summary>
/// <param name="AccountId">The account.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="Period">The fiscal period.</param>
public sealed record BudgetLineFilter(string? AccountId, string? CostCenterId, string? ProjectId, string? Period);
