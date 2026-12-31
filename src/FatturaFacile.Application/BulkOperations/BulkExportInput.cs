// <copyright file="BulkExportInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The request of an export.</summary>
public sealed record BulkExportInput : BulkSelectionInput
{
    /// <summary>Gets "csv" or "xlsx".</summary>
    public string? Format { get; init; }

    /// <summary>Gets the CSV delimiter.</summary>
    public string? Delimiter { get; init; }

    /// <summary>Gets a value indicating whether a CSV starts with a byte order mark.</summary>
    public bool? Bom { get; init; }

    /// <summary>Gets the columns, all when empty.</summary>
    public IReadOnlyList<string>? Columns { get; init; }
}
