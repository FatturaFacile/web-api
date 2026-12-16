// <copyright file="AnalyticalEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AnalyticalAccounting;

/// <summary>
/// The header of an entry of the management (analytical) ledger (Mod 018): a manual adjustment, a reversal or the result of an
/// apportionment run. It never touches the statutory general ledger; the journal entry and invoice ids are only correlation ids.
/// The Laravel table "analytical_entries".
/// </summary>
public sealed class AnalyticalEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the entry type (MANUAL_ADJUSTMENT, REVERSAL, STEP_DOWN_APPORTIONMENT, ...).</summary>
    public string EntryType { get; set; } = string.Empty;

    /// <summary>Gets or sets the posting date.</summary>
    public DateOnly PostingDate { get; set; }

    /// <summary>Gets or sets the month of the posting date, as "yyyy-MM".</summary>
    public string PeriodKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the kind of document the entry comes from.</summary>
    public string? SourceType { get; set; }

    /// <summary>Gets or sets the document the entry comes from.</summary>
    public Guid? SourceId { get; set; }

    /// <summary>Gets or sets the general ledger journal entry the entry is correlated with.</summary>
    public Guid? GlJournalEntryId { get; set; }

    /// <summary>Gets or sets the invoice the entry is correlated with.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the apportionment run that wrote the entry.</summary>
    public Guid? ApportionmentRunId { get; set; }

    /// <summary>Gets or sets a value indicating whether a reversal entry cancels this one.</summary>
    public bool IsReversed { get; set; }

    /// <summary>Gets or sets the reversal entry.</summary>
    public Guid? ReversedByEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
