// <copyright file="DmsOcrJobDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The text recognition of one version of a document.</summary>
public sealed record DmsOcrJobDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid DocumentId { get; init; }

    /// <summary>Gets the version that was read.</summary>
    public Guid DocumentVersionId { get; init; }

    /// <summary>Gets the state of the job.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the engine that read the file.</summary>
    public string? Engine { get; init; }

    /// <summary>Gets the number of pages that were read.</summary>
    public int? PageCount { get; init; }

    /// <summary>Gets the confidence of the engine, from 0 to 100.</summary>
    public decimal? Confidence { get; init; }

    /// <summary>Gets why the job failed.</summary>
    public string? FailureReason { get; init; }

    /// <summary>Gets how many times the job ran.</summary>
    public int Attempts { get; init; }

    /// <summary>Gets when the engine started.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets when the engine finished.</summary>
    public DateTime? FinishedAt { get; init; }

    /// <summary>Gets the recognised text; only sent when it was asked for.</summary>
    public string? TextContent { get; init; }
}
