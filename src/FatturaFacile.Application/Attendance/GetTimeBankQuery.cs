// <copyright file="GetTimeBankQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Reads the time bank of an employee.</summary>
/// <param name="EmployeeId">The person, null for the caller.</param>
public sealed record GetTimeBankQuery(Guid? EmployeeId) : IQuery<AttTimeBankStatusDto>;
