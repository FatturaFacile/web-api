// <copyright file="DunningEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.DebtCollection.History;

/// <summary>One entry of the chronological dunning history of a customer.</summary>
public sealed record DunningEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the event, for example "notice_generated".</summary>
    public string Event { get; init; } = string.Empty;

    /// <summary>Gets when it happened.</summary>
    public DateTime OccurredAt { get; init; }

    /// <summary>Gets the dunning level.</summary>
    public int? Level { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the kind of record the event is about.</summary>
    public string SubjectType { get; init; } = string.Empty;

    /// <summary>Gets the record the event is about.</summary>
    public string SubjectId { get; init; } = string.Empty;

    /// <summary>Gets the details; empty when there are none.</summary>
    public IReadOnlyDictionary<string, JsonElement> Payload { get; init; } = new Dictionary<string, JsonElement>(StringComparer.Ordinal);

    /// <summary>Gets the user who caused the event.</summary>
    public Guid? ActorId { get; init; }
}
