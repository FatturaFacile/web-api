// <copyright file="GetDepartmentCalendarQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The absence calendar of a department: absences, holidays and the minimum staffing day by day.</summary>
/// <param name="From">The first day (yyyy-MM-dd), the first of the current month when not sent.</param>
/// <param name="To">The last day (yyyy-MM-dd), the last of the current month when not sent.</param>
/// <param name="DepartmentId">The department to narrow to.</param>
/// <param name="Country">The country of the holidays, CH when not sent.</param>
/// <param name="CantonOrProvinceCode">The canton or province of the holidays.</param>
public sealed record GetDepartmentCalendarQuery(string? From, string? To, Guid? DepartmentId, string? Country, string? CantonOrProvinceCode) : IRequest<LmGanttDto>;
