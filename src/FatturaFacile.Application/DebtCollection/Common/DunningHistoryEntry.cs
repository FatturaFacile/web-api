// <copyright file="DunningHistoryEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>An event of the dunning history of a customer.</summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Event">The event, for example "notice_generated".</param>
/// <param name="SubjectType">The kind of record the event is about, for example "notice".</param>
/// <param name="SubjectId">The record.</param>
/// <param name="Level">The dunning level, if any.</param>
/// <param name="Amount">The amount, if any.</param>
/// <param name="Currency">The currency of the amount.</param>
/// <param name="Payload">The details.</param>
public sealed record DunningHistoryEntry(
    Guid CustomerId,
    string Event,
    string SubjectType,
    Guid SubjectId,
    int? Level,
    decimal? Amount,
    string? Currency,
    IReadOnlyDictionary<string, object?>? Payload);
