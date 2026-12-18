// <copyright file="ListExpenseReportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Lists expense reports: the caller's own, or for managers all of them.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Only this status.</param>
/// <param name="Mine">Only the reports of the caller.</param>
public sealed record ListExpenseReportsQuery(GridRequest Grid, string? Status, bool Mine) : IQuery<GridResult<ExpenseReportDto>>;
