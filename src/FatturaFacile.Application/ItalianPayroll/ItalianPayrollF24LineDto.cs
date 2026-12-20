// <copyright file="ItalianPayrollF24LineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>A line of the F24 payment of the payroll taxes of a month.</summary>
/// <param name="Section">The section of the form: "erario", "inps" or "inail".</param>
/// <param name="TaxCode">The tax code (codice tributo) or the contribution reason.</param>
/// <param name="Description">What is paid.</param>
/// <param name="ReferencePeriod">The month and year the payment refers to, like "03/2026".</param>
/// <param name="Amount">The amount to pay, with two decimals.</param>
public sealed record ItalianPayrollF24LineDto(string Section, string TaxCode, string Description, string ReferencePeriod, string Amount);
