// <copyright file="ProductionCostLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ManufacturingCosting;

/// <summary>One immutable work in progress posting of a production order; a correction is a new entry of the opposite sign.</summary>
public sealed class ProductionCostLedgerEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the ledger.</summary>
    public Guid CostLedgerId { get; set; }

    /// <summary>Gets or sets the production order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the entry type.</summary>
    public string EntryType { get; set; } = string.Empty;

    /// <summary>Gets or sets the posting date.</summary>
    public DateOnly PostingDate { get; set; }

    /// <summary>Gets or sets the type of the source document.</summary>
    public string? SourceType { get; set; }

    /// <summary>Gets or sets the source document.</summary>
    public string? SourceId { get; set; }

    /// <summary>Gets or sets the item.</summary>
    public Guid? MfgItemId { get; set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid? WorkCenterId { get; set; }

    /// <summary>Gets or sets the quantity, minutes for time entries.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the standard rate.</summary>
    public decimal StandardRate { get; set; }

    /// <summary>Gets or sets the actual rate.</summary>
    public decimal ActualRate { get; set; }

    /// <summary>Gets or sets the standard amount.</summary>
    public decimal StandardAmount { get; set; }

    /// <summary>Gets or sets the actual amount.</summary>
    public decimal ActualAmount { get; set; }

    /// <summary>Gets or sets the change of the WIP balance.</summary>
    public decimal WipDelta { get; set; }

    /// <summary>Gets or sets the WIP balance after the entry.</summary>
    public decimal WipBalanceAfter { get; set; }

    /// <summary>Gets or sets the journal entry.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
