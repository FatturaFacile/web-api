// <copyright file="SddReturnEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A rejected, returned or refunded direct debit (R-transaction) and what was done about it ("sdd_return_events", Laravel
/// "SddReturnEvent"). A debit has at most one event.
/// </summary>
public sealed class SddReturnEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest description of the reason.</summary>
    public const int ReasonDescriptionMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the debit that came back.</summary>
    public Guid CollectionItemId { get; set; }

    /// <summary>Gets or sets the mandate of the debit.</summary>
    public Guid MandateId { get; set; }

    /// <summary>Gets or sets the receivable of the debit.</summary>
    public Guid ReceivableItemId { get; set; }

    /// <summary>Gets or sets the ISO 20022 reason code, upper case.</summary>
    public string ReasonCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the description of the reason.</summary>
    public string? ReasonDescription { get; set; }

    /// <summary>Gets or sets the amount of the debit.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the fee the bank charged for the return.</summary>
    public decimal BankFee { get; set; }

    /// <summary>Gets or sets the file the return was read from, when it was imported.</summary>
    public string? SourceFile { get; set; }

    /// <summary>Gets or sets what happened to the mandate, "revoke", "suspend" or <see langword="null"/>.</summary>
    public string? MandateAction { get; set; }

    /// <summary>Gets or sets the entry that reversed the collection of the ledger.</summary>
    public Guid? ReversalJournalId { get; set; }

    /// <summary>Gets or sets when the return was processed.</summary>
    public DateTime ProcessedAt { get; set; }

    /// <summary>Gets or sets who processed the return.</summary>
    public Guid? ProcessedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
