// <copyright file="GetChildAllowanceOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Reads the child allowances of the employees for a month.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="EmployeeId">The employee to keep, none for everyone.</param>
public sealed record GetChildAllowanceOverviewQuery(int? Year, int? Month, Guid? EmployeeId) : IQuery<ChildAllowanceOverviewDto>;
