// <copyright file="ExportJobDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>An export of the history. The storage path never leaves the API.</summary>
public sealed record ExportJobDto
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the dataset.</summary>
    public required string Dataset { get; init; }

    /// <summary>Gets the status.</summary>
    public required string Status { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly? PeriodFrom { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly? PeriodTo { get; init; }

    /// <summary>Gets the download name.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets the size.</summary>
    public long? SizeBytes { get; init; }

    /// <summary>Gets the rows.</summary>
    public int? RowCount { get; init; }

    /// <summary>Gets the error.</summary>
    public string? Error { get; init; }

    /// <summary>Gets the schedule.</summary>
    public Guid? ScheduleId { get; init; }

    /// <summary>Gets a value indicating whether the file can be downloaded.</summary>
    public bool IsDownloadable { get; init; }

    /// <summary>Gets when the run started.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets when the run ended.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets when the file is removed.</summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>Gets when the export was requested.</summary>
    public DateTime? CreatedAt { get; init; }
}
