// <copyright file="BatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Notices;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>A dispatch batch with its progress.</summary>
public sealed record BatchDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the status: pending, processing, completed, partial or failed.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the number of notices.</summary>
    public int Total { get; init; }

    /// <summary>Gets the number of notices sent.</summary>
    public int Sent { get; init; }

    /// <summary>Gets the number of notices that failed.</summary>
    public int Failed { get; init; }

    /// <summary>Gets when the dispatch started.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets when every notice had been tried.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets when the batch was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the notices of the batch; <see langword="null"/> in a list of batches.</summary>
    public IReadOnlyList<NoticeDto>? Notices { get; init; }
}
