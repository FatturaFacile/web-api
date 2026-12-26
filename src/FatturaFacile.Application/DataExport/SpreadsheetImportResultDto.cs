// <copyright file="SpreadsheetImportResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>The outcome of an import.</summary>
/// <param name="DryRun">Whether nothing was written.</param>
/// <param name="Total">The data rows.</param>
/// <param name="Created">The rows created (or that would be).</param>
/// <param name="Skipped">The duplicates.</param>
/// <param name="Failed">The invalid rows.</param>
/// <param name="Errors">The invalid rows with their reasons.</param>
/// <param name="Duplicates">The lines of the duplicates.</param>
public sealed record SpreadsheetImportResultDto(
    bool DryRun,
    int Total,
    int Created,
    int Skipped,
    int Failed,
    IReadOnlyList<SpreadsheetRowErrorDto> Errors,
    IReadOnlyList<int> Duplicates);
