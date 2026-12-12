// <copyright file="EffectStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>One step to write in the audit trail of an effect.</summary>
/// <param name="EffectId">The effect.</param>
/// <param name="EventType">The event.</param>
/// <param name="ToStatus">The status after.</param>
/// <param name="Date">The day of the event.</param>
public sealed record EffectStep(Guid EffectId, string EventType, string ToStatus, DateOnly Date)
{
    /// <summary>Gets the status before.</summary>
    public string? FromStatus { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the ledger entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the protest case.</summary>
    public Guid? DossierId { get; init; }

    /// <summary>Gets the presentation list.</summary>
    public Guid? ListId { get; init; }

    /// <summary>Gets the figures of the event.</summary>
    public IReadOnlyDictionary<string, object?>? Financials { get; init; }
}
