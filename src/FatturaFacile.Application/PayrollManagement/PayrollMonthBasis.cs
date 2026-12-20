// <copyright file="PayrollMonthBasis.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>What the calculation of the payslip of an employee in a month starts from.</summary>
/// <param name="Employee">The employee.</param>
/// <param name="Profile">The payroll profile of the employee, when there is one.</param>
/// <param name="Inputs">The variable inputs of the month.</param>
/// <param name="Settings">The saved Swiss payroll settings of the company (the default rates are used when there are none).</param>
public sealed record PayrollMonthBasis(Employee Employee, PayrollEmployeeProfile? Profile, IReadOnlyList<PayrollTimeInput> Inputs, PayrollSwissSettings? Settings = null);
