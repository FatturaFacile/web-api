// <copyright file="ListLedgersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Lists the accrual ledgers: all of them for a manager, the own ones for everybody else.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The employee to keep, as sent (managers only).</param>
/// <param name="FiscalYear">The fiscal year to keep, or null.</param>
/// <param name="Country">The country to keep, or null.</param>
/// <param name="LeaveType">The leave type code to keep, or null.</param>
public sealed record ListLedgersQuery(GridRequest Grid, string? EmployeeId, int? FiscalYear, string? Country, string? LeaveType) : IRequest<GridResult<LmLedgerDto>>;
