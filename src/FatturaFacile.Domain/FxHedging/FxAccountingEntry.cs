// <copyright file="FxAccountingEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>
/// The accounting entry generated for a derivative event (valuation, settlement, recycling): proposed first, then posted to the general ledger.
/// The Laravel table "fxh_accounting_entries".
/// </summary>
public sealed class FxAccountingEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the contract.</summary>
    public Guid ContractId { get; set; }

    /// <summary>Gets or sets the allocation a settlement belongs to.</summary>
    public Guid? AllocationId { get; set; }

    /// <summary>Gets or sets the valuation a revaluation belongs to.</summary>
    public Guid? ValuationId { get; set; }

    /// <summary>Gets or sets the event, one of <see cref="FxEntryEvents"/>.</summary>
    public string EventType { get; set; } = FxEntryEvents.Valuation;

    /// <summary>Gets or sets the posting day.</summary>
    public DateOnly EntryDate { get; set; }

    /// <summary>Gets or sets the accounting standard, OIC32 or FER27.</summary>
    public string Standard { get; set; } = string.Empty;

    /// <summary>Gets or sets the jurisdiction.</summary>
    public string Jurisdiction { get; set; } = FxHedgingDefaults.Italy;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the lines as a JSON array of <see cref="FxEntryLine"/>.</summary>
    public string Lines { get; set; } = "[]";

    /// <summary>Gets or sets the total of the debits.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="FxEntryStatuses"/>.</summary>
    public string Status { get; set; } = FxEntryStatuses.Proposed;

    /// <summary>Gets or sets the journal entry the entry was posted as.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the posting time.</summary>
    public DateTime? PostedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
