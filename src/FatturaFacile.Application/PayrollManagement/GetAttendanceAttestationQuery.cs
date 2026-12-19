// <copyright file="GetAttendanceAttestationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the days in Switzerland, the remote days in Italy and the compliance with the daily return of a worker in a year.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Filter">The year.</param>
public sealed record GetAttendanceAttestationQuery(Guid EmployeeId, FrontierFilter Filter) : IQuery<FrontierAttestationDto>, IFrontierFiltered;
