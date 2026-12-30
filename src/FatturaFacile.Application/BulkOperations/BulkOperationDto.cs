// <copyright file="BulkOperationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A bulk operation and its progress.</summary>
public record BulkOperationDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the entity key.</summary>
    public string EntityType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the data rows.</summary>
    public int TotalRows { get; init; }

    /// <summary>Gets the processed rows.</summary>
    public int ProcessedRows { get; init; }

    /// <summary>Gets the written rows.</summary>
    public int SuccessRows { get; init; }

    /// <summary>Gets the rejected rows.</summary>
    public int ErrorRows { get; init; }

    /// <summary>Gets the duplicate rows.</summary>
    public int DuplicateRows { get; init; }

    /// <summary>Gets the progress from 0 to 100.</summary>
    public int ProgressPercent { get; init; }

    /// <summary>Gets the file name.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets a value indicating whether an error report can be downloaded.</summary>
    public bool HasErrorReport { get; init; }

    /// <summary>Gets a value indicating whether a produced file can be downloaded.</summary>
    public bool HasOutputFile { get; init; }

    /// <summary>Gets a value indicating whether the operation can be undone.</summary>
    public bool CanRollback { get; init; }

    /// <summary>Gets a value indicating whether the operation has ended.</summary>
    public bool IsFinished { get; init; }

    /// <summary>Gets the chosen options.</summary>
    public BulkImportOptions? Options { get; init; }

    /// <summary>Gets the run counters.</summary>
    public BulkImportSummary? Summary { get; init; }

    /// <summary>Gets the dry-run result.</summary>
    public BulkDryRunSummary? DryRun { get; init; }

    /// <summary>Gets how an export was produced.</summary>
    public BulkExportOptions? Export { get; init; }

    /// <summary>Gets the changes of a bulk update.</summary>
    public IReadOnlyList<BulkAppliedChange>? Changes { get; init; }

    /// <summary>Gets what a merge did.</summary>
    public BulkMergeInfo? Merge { get; init; }

    /// <summary>Gets why the operation failed.</summary>
    public string? FailureReason { get; init; }

    /// <summary>Gets when the run started.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets when the run ended.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets when the operation was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets who started it.</summary>
    public BulkUserDto? User { get; init; }
}
