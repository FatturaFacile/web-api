// <copyright file="BulkImportInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The options a preview or start request may change; null keeps the stored value.</summary>
public sealed record BulkImportInput
{
    /// <summary>Gets the field of every column header.</summary>
    public IReadOnlyDictionary<string, string?>? Mapping { get; init; }

    /// <summary>Gets the duplicate key; empty removes it.</summary>
    public string? DedupeKey { get; init; }

    /// <summary>Gets what happens to a duplicate.</summary>
    public string? DedupeStrategy { get; init; }

    /// <summary>Gets how an existing record is updated.</summary>
    public string? UpdateMode { get; init; }

    /// <summary>Gets the enabled normalizers.</summary>
    public IReadOnlyList<string>? Normalizations { get; init; }

    /// <summary>Gets the CSV delimiter.</summary>
    public string? Delimiter { get; init; }

    /// <summary>Gets the CSV encoding.</summary>
    public string? Encoding { get; init; }

    /// <summary>Gets the number of rows of a preview, 1 to 100.</summary>
    public int? SampleSize { get; init; }

    /// <summary>Gets a value indicating whether the whole file is checked.</summary>
    public bool FullDryRun { get; init; }
}
