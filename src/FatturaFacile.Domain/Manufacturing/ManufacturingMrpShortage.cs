// <copyright file="ManufacturingMrpShortage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The shortage of one item found by a run.</summary>
public sealed class ManufacturingMrpShortage : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid MrpRunId { get; set; }

    /// <summary>Gets or sets the item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the first day short.</summary>
    public DateOnly RequiredDate { get; set; }

    /// <summary>Gets or sets the demand of the horizon.</summary>
    public decimal GrossRequirement { get; set; }

    /// <summary>Gets or sets the free stock.</summary>
    public decimal AvailableInventory { get; set; }

    /// <summary>Gets or sets the expected receipts.</summary>
    public decimal ScheduledReceipts { get; set; }

    /// <summary>Gets or sets the safety stock.</summary>
    public decimal SafetyStock { get; set; }

    /// <summary>Gets or sets the missing quantity.</summary>
    public decimal NetShortage { get; set; }

    /// <summary>Gets or sets the action, "purchase_order" or "make_order".</summary>
    public string RecommendedAction { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
