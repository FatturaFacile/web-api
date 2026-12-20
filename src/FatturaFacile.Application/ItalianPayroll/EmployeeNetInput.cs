// <copyright file="EmployeeNetInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The net salary of an employee in the figures of the consultant.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="NetAmount">The net salary.</param>
public sealed record EmployeeNetInput(Guid? EmployeeId, decimal? NetAmount);
