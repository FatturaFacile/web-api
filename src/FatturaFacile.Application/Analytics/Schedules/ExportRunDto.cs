// <copyright file="ExportRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>One line of the execution log.</summary>
public sealed record ExportRunDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the report.</summary>
    public Guid? DesignedReportId { get; init; }

    /// <summary>Gets the schedule.</summary>
    public Guid? ScheduleId { get; init; }

    /// <summary>Gets the dataset.</summary>
    public string Dataset { get; init; } = string.Empty;

    /// <summary>Gets the format.</summary>
    public string Format { get; init; } = string.Empty;

    /// <summary>Gets the locale.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the rows.</summary>
    public int RowCount { get; init; }

    /// <summary>Gets a value indicating whether rows were left out.</summary>
    public bool Truncated { get; init; }

    /// <summary>Gets the duration.</summary>
    public int? DurationMs { get; init; }

    /// <summary>Gets the size.</summary>
    public long? SizeBytes { get; init; }

    /// <summary>Gets the error.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets the time of the run.</summary>
    public DateTimeOffset? ExecutedAt { get; init; }

    /// <summary>Gets the signed path of the stored file, when there is one.</summary>
    public string? DownloadUrl { get; init; }
}
