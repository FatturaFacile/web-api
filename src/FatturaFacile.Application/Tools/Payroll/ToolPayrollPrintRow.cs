// <copyright file="ToolPayrollPrintRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>A row of a printed payroll estimate.</summary>
/// <param name="LabelKey">The key of the label.</param>
/// <param name="RatePercent">The rate, when the row has one.</param>
/// <param name="Month">The amount of one instalment.</param>
/// <param name="Year">The amount of the year.</param>
internal sealed record ToolPayrollPrintRow(string LabelKey, decimal? RatePercent, decimal Month, decimal Year);
