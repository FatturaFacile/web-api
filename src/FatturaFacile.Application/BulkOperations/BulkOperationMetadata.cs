// <copyright file="BulkOperationMetadata.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The stored document of an operation.</summary>
public sealed record BulkOperationMetadata
{
    /// <summary>Gets or sets the uploaded file.</summary>
    public BulkFileInfo? File { get; set; }

    /// <summary>Gets or sets the import options.</summary>
    public BulkImportOptions? Options { get; set; }

    /// <summary>Gets or sets the dry-run result.</summary>
    public BulkDryRunSummary? DryRun { get; set; }

    /// <summary>Gets or sets the run counters.</summary>
    public BulkImportSummary? Summary { get; set; }
}
