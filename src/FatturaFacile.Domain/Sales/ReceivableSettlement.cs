// <copyright file="ReceivableSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The settlement of (part of) an open item (table "receivable_allocations", Laravel "ReceivableAllocation"): a payment, a
/// credit note, a discount, a write-off or a debit adjustment (a negative amount that reopens the item). Allocations are
/// never deleted: a reversal marks them.
/// </summary>
/// <param name="receivableItemId">The settled open item.</param>
/// <param name="sourceType">The kind of settlement, a wire value of the receivables allocation type.</param>
/// <param name="origin">"manual" for an allocation entered by a user, "sync" for the mirror of the invoice payments.</param>
/// <param name="amount">The amount; negative for a debit adjustment.</param>
/// <param name="valueDate">The value date.</param>
public sealed class ReceivableSettlement(Guid receivableItemId, string sourceType, string origin, decimal amount, DateOnly valueDate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The origin of an allocation entered by a user.</summary>
    public const string OriginManual = "manual";

    /// <summary>The origin of the mirror of the payments recorded on the invoice.</summary>
    public const string OriginSync = "sync";

    /// <summary>The maximum length of the reference.</summary>
    public const int ReferenceMaxLength = 100;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the settled open item.
    /// </summary>
    public Guid ReceivableItemId { get; } = receivableItemId;

    /// <summary>
    /// Gets the kind of settlement.
    /// </summary>
    public string SourceType { get; } = sourceType;

    /// <summary>
    /// Gets the origin ("manual" or "sync").
    /// </summary>
    public string Origin { get; } = origin;

    /// <summary>
    /// Gets the source document (a ledger payment entry, a credit note or the invoice).
    /// </summary>
    public Guid? SourceId { get; private set; }

    /// <summary>
    /// Gets the reference of the source.
    /// </summary>
    public string? SourceReference { get; private set; }

    /// <summary>
    /// Gets the amount; negative for a debit adjustment.
    /// </summary>
    public decimal Amount { get; } = amount;

    /// <summary>
    /// Gets the value date.
    /// </summary>
    public DateOnly ValueDate { get; } = valueDate;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the user who entered the allocation.
    /// </summary>
    public Guid? AllocatedBy { get; private set; }

    /// <summary>
    /// Gets when the allocation was reversed.
    /// </summary>
    public DateTime? ReversedAt { get; private set; }

    /// <summary>
    /// Gets the user who reversed the allocation.
    /// </summary>
    public Guid? ReversedBy { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the allocation is reversed.
    /// </summary>
    public bool IsReversed => ReversedAt is not null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the source of the allocation.
    /// </summary>
    /// <param name="sourceId">The source document.</param>
    /// <param name="reference">The reference.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="allocatedBy">The user.</param>
    public void Record(Guid? sourceId, string? reference, string? notes, Guid? allocatedBy)
    {
        SourceId = sourceId;
        SourceReference = reference;
        Notes = notes;
        AllocatedBy = allocatedBy;
    }

    /// <summary>
    /// Reverses the allocation.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="by">Who.</param>
    public void Reverse(DateTime at, Guid? by)
    {
        ReversedAt = at;
        ReversedBy = by;
    }
}
