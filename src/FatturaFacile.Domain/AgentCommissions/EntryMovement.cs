// <copyright file="EntryMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// A change of the payable amount of a ledger entry (table "agc_entry_movements"): the history that explains how the
/// eligible amount of an entry came to be.
/// </summary>
public sealed class EntryMovement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest note.</summary>
    public const int NoteMaxLength = 250;

    /// <summary>
    /// Initializes a new instance of the <see cref="EntryMovement"/> class.
    /// </summary>
    /// <param name="entryId">The entry.</param>
    /// <param name="kind">The kind, one of <see cref="MovementKinds"/>.</param>
    /// <param name="amount">The signed change of the eligible amount.</param>
    /// <param name="occurredOn">The day of the change.</param>
    /// <param name="note">The note, when any.</param>
    public EntryMovement(Guid entryId, string kind, decimal amount, DateOnly occurredOn, string? note)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);
        EntryId = entryId;
        Kind = kind;
        Amount = amount;
        OccurredOn = occurredOn;
        Note = note;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the entry.</summary>
    public Guid EntryId { get; }

    /// <summary>Gets the kind of movement.</summary>
    public string Kind { get; }

    /// <summary>Gets the signed change of the eligible amount.</summary>
    public decimal Amount { get; }

    /// <summary>Gets the day of the change.</summary>
    public DateOnly OccurredOn { get; }

    /// <summary>Gets the note.</summary>
    public string? Note { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
