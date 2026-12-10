// <copyright file="ListBudgetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Lists the token budgets with the consumption of a billing period (Laravel "BudgetController@index").
/// </summary>
/// <param name="Period">The billing period, "YYYY-MM"; the current month when it is missing or malformed.</param>
public sealed record ListBudgetsQuery(string? Period) : IQuery<IReadOnlyList<BudgetDto>>;
