// <copyright file="FringeBenefitInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The fringe benefit of an employee for the month.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Amount">The value of the benefit.</param>
public sealed record FringeBenefitInput(Guid? EmployeeId, decimal? Amount);
