// <copyright file="ToolPayrollPrint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>What a printed payroll estimate shows.</summary>
/// <param name="TitleKey">The key of the title.</param>
/// <param name="FileName">The file name without year and extension.</param>
/// <param name="Year">The calendar year.</param>
/// <param name="Subtitle">The line under the title.</param>
/// <param name="Rows">The table.</param>
/// <param name="Notes">Translated lines under the table.</param>
/// <param name="Warnings">The warning codes.</param>
internal sealed record ToolPayrollPrint(
    string TitleKey,
    string FileName,
    int Year,
    string Subtitle,
    IReadOnlyList<ToolPayrollPrintRow> Rows,
    IReadOnlyList<string> Notes,
    IReadOnlyList<string> Warnings);
