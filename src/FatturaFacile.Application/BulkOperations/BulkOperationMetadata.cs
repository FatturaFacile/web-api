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

    /// <summary>Gets or sets how an export was produced.</summary>
    public BulkExportOptions? Export { get; set; }

    /// <summary>Gets or sets the records a bulk update selected.</summary>
    public BulkSelectionInput? Selection { get; set; }

    /// <summary>Gets or sets the changes of a bulk update.</summary>
    public IReadOnlyList<BulkAppliedChange>? Changes { get; set; }

    /// <summary>Gets or sets what a merge did.</summary>
    public BulkMergeInfo? Merge { get; set; }

    /// <summary>Gets or sets the companies and branches the operation was limited to.</summary>
    public BulkScope? Scope { get; set; }
}
