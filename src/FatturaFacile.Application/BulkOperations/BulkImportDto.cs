// <copyright file="BulkImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A new import with the file analysis and the suggested mapping.</summary>
public sealed record BulkImportDto : BulkOperationDto
{
    /// <summary>Gets the file analysis.</summary>
    public BulkFileInfo? File { get; init; }

    /// <summary>Gets the suggested field of every column.</summary>
    public IReadOnlyDictionary<string, string?> SuggestedMapping { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);
}
