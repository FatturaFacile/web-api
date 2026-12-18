// <copyright file="GetAttendanceStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Reads the clock widget of the caller, or of another employee for the personnel office.</summary>
/// <param name="EmployeeId">The employee, the caller when empty.</param>
public sealed record GetAttendanceStatusQuery(Guid? EmployeeId) : IQuery<AttStatusDto>;
