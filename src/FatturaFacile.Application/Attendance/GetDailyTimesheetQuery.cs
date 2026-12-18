// <copyright file="GetDailyTimesheetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Reads the breakdown of one working day.</summary>
/// <param name="WorkDate">The local day.</param>
/// <param name="EmployeeId">The person, null for the caller.</param>
public sealed record GetDailyTimesheetQuery(DateOnly WorkDate, Guid? EmployeeId) : IQuery<AttDailyDto>;
