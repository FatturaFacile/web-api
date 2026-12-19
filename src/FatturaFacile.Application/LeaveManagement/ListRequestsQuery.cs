// <copyright file="ListRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Lists the leave requests: all of them for a manager (employee_id narrows the list), the own ones for everybody else.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The employee to keep, as sent (managers only).</param>
/// <param name="DepartmentId">The department to keep, as sent.</param>
/// <param name="Country">The country to keep, or null.</param>
/// <param name="LeaveType">The leave type code to keep, or null.</param>
/// <param name="Status">The status to keep, or null.</param>
/// <param name="From">The first day of the period, as sent: requests ending on or after it are kept.</param>
/// <param name="To">The last day of the period, as sent: requests starting on or before it are kept.</param>
public sealed record ListRequestsQuery(GridRequest Grid, string? EmployeeId, string? DepartmentId, string? Country, string? LeaveType, string? Status, string? From, string? To)
    : IRequest<GridResult<LmRequestDto>>;
