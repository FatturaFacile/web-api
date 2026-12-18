// <copyright file="ListLeaveBalancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Lists the leave balances, latest year first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The employee to narrow to.</param>
public sealed record ListLeaveBalancesQuery(GridRequest Grid, Guid? EmployeeId) : IRequest<GridResult<LeaveBalanceDto>>;
