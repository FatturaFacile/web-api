// <copyright file="ListHealthExpensesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Lists the flagged expenses, latest payment first.</summary>
/// <param name="Year">The payment year, or null for every year.</param>
/// <param name="PerPage">The requested page size, or null for the default.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListHealthExpensesQuery(int? Year, int? PerPage, GridRequest Grid) : IRequest<GridResult<HealthExpenseDto>>;
