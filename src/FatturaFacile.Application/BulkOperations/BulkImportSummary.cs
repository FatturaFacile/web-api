// <copyright file="BulkImportSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The counters of an import run.</summary>
public sealed record BulkImportSummary
{
    /// <summary>Gets or sets the processed rows.</summary>
    public int Processed { get; set; }

    /// <summary>Gets or sets the rows written or already up to date.</summary>
    public int Success { get; set; }

    /// <summary>Gets or sets the rejected rows.</summary>
    public int Errors { get; set; }

    /// <summary>Gets or sets the duplicate rows.</summary>
    public int Duplicates { get; set; }

    /// <summary>Gets or sets the rows with warnings.</summary>
    public int Warnings { get; set; }

    /// <summary>Gets or sets the created records.</summary>
    public int Created { get; set; }

    /// <summary>Gets or sets the updated records.</summary>
    public int Updated { get; set; }

    /// <summary>Gets or sets the skipped duplicates.</summary>
    public int Skipped { get; set; }

    /// <summary>Gets or sets the duplicates parked for review.</summary>
    public int Flagged { get; set; }

    /// <summary>Gets or sets the duplicates with nothing to change.</summary>
    public int Unchanged { get; set; }
}
