// <copyright file="GetMonthlyTimesheetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Reads the monthly timesheet of an employee.</summary>
/// <param name="EmployeeId">The person, null for the caller.</param>
/// <param name="Year">The year, the current one when null.</param>
/// <param name="Month">The month, the current one when null.</param>
/// <param name="Jurisdiction">The labour regime filter; the regime comes from the profile of the employee, the value is only validated.</param>
public sealed record GetMonthlyTimesheetQuery(Guid? EmployeeId, int? Year, int? Month, string? Jurisdiction) : IQuery<AttMonthlyDto>;
