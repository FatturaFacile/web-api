// <copyright file="SummarizeHealthExpensesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Totals the expenses paid in a year.</summary>
/// <param name="Year">The payment year.</param>
public sealed record SummarizeHealthExpensesQuery(int? Year) : IRequest<HealthExpenseSummaryDto>;
