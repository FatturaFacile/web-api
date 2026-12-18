// <copyright file="PayslipEmployeeKey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>The identifiers an employee can be recognised by on a page.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="SwissAhvNumber">The AHV number.</param>
/// <param name="ItalianTaxCode">The Italian tax code.</param>
/// <param name="EmployeeNumber">The employee number.</param>
public sealed record PayslipEmployeeKey(Guid EmployeeId, string? SwissAhvNumber, string? ItalianTaxCode, string EmployeeNumber);
