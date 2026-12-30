// <copyright file="ToolPayrollAmountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>A figure per salary instalment and per year.</summary>
/// <param name="Month">The amount of one instalment.</param>
/// <param name="Year">The amount of the year.</param>
public sealed record ToolPayrollAmountDto(decimal Month, decimal Year);
