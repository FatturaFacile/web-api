// <copyright file="GetEmployeeProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Reads the payroll profile of an employee.</summary>
/// <param name="EmployeeId">The employee.</param>
public sealed record GetEmployeeProfileQuery(Guid EmployeeId) : IQuery<PayrollEmployeeProfileDto>;
