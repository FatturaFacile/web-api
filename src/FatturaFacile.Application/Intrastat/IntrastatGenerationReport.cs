// <copyright file="IntrastatGenerationReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>What the generation of a declaration did; it is kept in the declaration.</summary>
/// <param name="GeneratedAt">When the declaration was generated.</param>
/// <param name="From">The first day of the period.</param>
/// <param name="To">The last day of the period.</param>
/// <param name="DocumentsConsidered">How many invoices with a partner in another member state the period has.</param>
/// <param name="RowsRead">How many rows those invoices have.</param>
/// <param name="LinesGenerated">How many lines the declaration got.</param>
/// <param name="Skipped">The rows that were not declared.</param>
/// <param name="Warnings">What the user still has to complete.</param>
public sealed record IntrastatGenerationReport(
    DateTime GeneratedAt,
    DateOnly From,
    DateOnly To,
    int DocumentsConsidered,
    int RowsRead,
    int LinesGenerated,
    IReadOnlyList<IntrastatSkippedRow> Skipped,
    IReadOnlyList<string> Warnings);
