// <copyright file="BulkExportOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>How an export was produced.</summary>
/// <param name="Format">"csv" or "xlsx".</param>
/// <param name="Delimiter">The CSV delimiter.</param>
/// <param name="Bom">Whether a CSV starts with a byte order mark.</param>
/// <param name="Columns">The columns.</param>
/// <param name="Filters">The filters.</param>
/// <param name="Search">The search.</param>
public sealed record BulkExportOptions(
    string Format,
    string Delimiter,
    bool Bom,
    IReadOnlyList<string> Columns,
    IReadOnlyDictionary<string, string>? Filters,
    string? Search);
