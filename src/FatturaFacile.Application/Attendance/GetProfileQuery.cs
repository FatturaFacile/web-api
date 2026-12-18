// <copyright file="GetProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Reads the labour regime profile of an employee: the saved one, or the defaults of the company when none was saved.</summary>
/// <param name="EmployeeId">The person, the user of the employee.</param>
public sealed record GetProfileQuery(Guid EmployeeId) : IQuery<AttProfileDto>;
