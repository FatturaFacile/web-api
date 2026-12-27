// <copyright file="BackgroundTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The representation of a background task.</summary>
public sealed record BackgroundTaskDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the queue.</summary>
    public string Queue { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the task is final.</summary>
    public bool IsFinal { get; init; }

    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the progress, 0 to 100.</summary>
    public int Progress { get; init; }

    /// <summary>Gets the rows to process.</summary>
    public int? TotalRows { get; init; }

    /// <summary>Gets the processed rows.</summary>
    public int ProcessedRows { get; init; }

    /// <summary>Gets the rejected rows.</summary>
    public int FailedRows { get; init; }

    /// <summary>Gets the attempts.</summary>
    public int Attempts { get; init; }

    /// <summary>Gets the outcome summary.</summary>
    public JsonElement? Summary { get; init; }

    /// <summary>Gets the failure code.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets the failure message.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets a value indicating whether a result can be downloaded.</summary>
    public bool HasArtifact { get; init; }

    /// <summary>Gets the result file name.</summary>
    public string? ArtifactName { get; init; }

    /// <summary>Gets a value indicating whether an error report exists.</summary>
    public bool HasErrorReport { get; init; }

    /// <summary>Gets a value indicating whether a cancellation was requested.</summary>
    public bool CancelRequested { get; init; }

    /// <summary>Gets the start instant.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets the end instant.</summary>
    public DateTime? FinishedAt { get; init; }

    /// <summary>Gets the removal instant.</summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }
}
