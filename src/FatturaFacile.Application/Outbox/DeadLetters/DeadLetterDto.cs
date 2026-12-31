// <copyright file="DeadLetterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox.DeadLetters;

/// <summary>A message of the dead-letter queue.</summary>
public sealed record DeadLetterDto
{
    /// <summary>Gets the event identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the aggregate.</summary>
    public Guid AggregateId { get; init; }

    /// <summary>Gets the event type.</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>Gets the contract version.</summary>
    public int EventVersion { get; init; }

    /// <summary>Gets the status code.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the localized status label.</summary>
    public string StatusLabel { get; init; } = string.Empty;

    /// <summary>Gets the failed attempts.</summary>
    public int Attempts { get; init; }

    /// <summary>Gets the error of the last attempt.</summary>
    public string? LastError { get; init; }

    /// <summary>Gets the correlation id.</summary>
    public string? CorrelationId { get; init; }

    /// <summary>Gets when the fact happened (UTC).</summary>
    public DateTime OccurredAt { get; init; }

    /// <summary>Gets when the message was dead-lettered (UTC).</summary>
    public DateTime? DeadLetteredAt { get; init; }

    /// <summary>Gets how many times the message was replayed.</summary>
    public int ReplayCount { get; init; }
}
