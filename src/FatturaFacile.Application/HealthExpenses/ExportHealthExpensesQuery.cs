// <copyright file="ExportHealthExpensesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Reads the data of the expenses paid in a year.</summary>
/// <param name="Year">The payment year.</param>
/// <param name="Format">"json" (default) or "csv".</param>
public sealed record ExportHealthExpensesQuery(int? Year, string? Format) : IRequest<HealthExpenseExportDto>;
