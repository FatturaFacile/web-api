// <copyright file="ToolPayrollLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>A deduction of the employee or a contribution of the employer, as a positive amount.</summary>
/// <param name="Code">One of <see cref="ToolPayrollLineCodes"/>.</param>
/// <param name="RatePercent">The rate applied, when the line has one.</param>
/// <param name="Month">The amount of one salary instalment.</param>
/// <param name="Year">The amount of the year.</param>
public sealed record ToolPayrollLineDto(string Code, decimal? RatePercent, decimal Month, decimal Year);
