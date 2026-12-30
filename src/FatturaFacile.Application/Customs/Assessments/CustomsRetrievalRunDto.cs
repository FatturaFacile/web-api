// <copyright file="CustomsRetrievalRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>A retrieval run.</summary>
public sealed record CustomsRetrievalRunDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the channel.</summary>
    public string Gateway { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public DateOnly DateFrom { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly DateTo { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the decisions listed.</summary>
    public int ListedCount { get; init; }

    /// <summary>Gets the decisions archived.</summary>
    public int StoredCount { get; init; }

    /// <summary>Gets the decisions already archived.</summary>
    public int DuplicateCount { get; init; }

    /// <summary>Gets the decisions that failed.</summary>
    public int FailedCount { get; init; }

    /// <summary>Gets the errors.</summary>
    public IReadOnlyList<CustomsRetrievalError> Errors { get; init; } = [];

    /// <summary>Gets when the run started.</summary>
    public DateTime StartedAt { get; init; }

    /// <summary>Gets when the run ended.</summary>
    public DateTime? FinishedAt { get; init; }
}
