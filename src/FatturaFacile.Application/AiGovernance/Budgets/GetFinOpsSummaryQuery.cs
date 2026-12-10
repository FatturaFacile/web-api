// <copyright file="GetFinOpsSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Reads the FinOps dashboard of a billing period (Laravel "BudgetController@summary").
/// </summary>
/// <param name="Period">The billing period, "YYYY-MM"; the current month when it is missing or malformed.</param>
public sealed record GetFinOpsSummaryQuery(string? Period) : IQuery<FinOpsSummaryDto>;
