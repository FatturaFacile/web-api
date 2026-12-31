// <copyright file="BulkImportOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The chosen mapping and options of an import.</summary>
public sealed record BulkImportOptions
{
    /// <summary>Gets the field of every column header.</summary>
    public IReadOnlyDictionary<string, string?> Mapping { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets the duplicate key.</summary>
    public string? DedupeKey { get; init; }

    /// <summary>Gets what happens to a duplicate.</summary>
    public string DedupeStrategy { get; init; } = BulkValueNames.Skip;

    /// <summary>Gets how an existing record is updated.</summary>
    public string UpdateMode { get; init; } = BulkValueNames.MergeNonEmpty;

    /// <summary>Gets the enabled normalizers; all when null.</summary>
    public IReadOnlyList<string>? Normalizations { get; init; }

    /// <summary>Gets the CSV delimiter.</summary>
    public string Delimiter { get; init; } = ",";

    /// <summary>Gets the CSV encoding.</summary>
    public string Encoding { get; init; } = "UTF-8";
}
