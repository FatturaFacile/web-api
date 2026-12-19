// <copyright file="ListReportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Lists the expense reports: the own ones, or every one for the managers.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep.</param>
/// <param name="EmployeeId">The employee to keep.</param>
/// <param name="PeriodFrom">The first day the period must reach.</param>
/// <param name="PeriodTo">The last day the period may start.</param>
/// <param name="Search">The text to find in the number and in the title.</param>
public sealed record ListReportsQuery(GridRequest Grid, string? Status, Guid? EmployeeId, DateOnly? PeriodFrom, DateOnly? PeriodTo, string? Search)
    : IRequest<GridResult<ExpenseClaimDto>>;
