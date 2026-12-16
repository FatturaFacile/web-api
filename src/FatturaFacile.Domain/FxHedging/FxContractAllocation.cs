// <copyright file="FxContractAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The allocation of a contract to an invoice or an order, the Laravel table "fxh_contract_allocations".</summary>
public sealed class FxContractAllocation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the contract.</summary>
    public Guid ContractId { get; set; }

    /// <summary>Gets or sets the type of item, one of <see cref="FxCommercialItemTypes"/>.</summary>
    public string ItemType { get; set; } = FxCommercialItemTypes.CustomerInvoice;

    /// <summary>Gets or sets the item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the number of the item.</summary>
    public string? ItemReference { get; set; }

    /// <summary>Gets or sets the currency of the item.</summary>
    public string ItemCurrency { get; set; } = string.Empty;

    /// <summary>Gets or sets the due date of the item.</summary>
    public DateOnly? ItemDueDate { get; set; }

    /// <summary>Gets or sets the amount in the currency of the item.</summary>
    public decimal AllocatedAmount { get; set; }

    /// <summary>Gets or sets the equivalent in the buy currency of the contract.</summary>
    public decimal AllocatedNotional { get; set; }

    /// <summary>Gets or sets the locked-in forward rate.</summary>
    public decimal LockedRate { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="FxAllocationStatuses"/>.</summary>
    public string Status { get; set; } = FxAllocationStatuses.Open;

    /// <summary>Gets or sets the amount settled.</summary>
    public decimal SettledAmount { get; set; }

    /// <summary>Gets or sets the settlement day.</summary>
    public DateOnly? SettlementDate { get; set; }

    /// <summary>Gets or sets the spot rate of the settlement.</summary>
    public decimal? SettlementSpotRate { get; set; }

    /// <summary>Gets or sets the hedged value in the reporting currency.</summary>
    public decimal? HedgedValueReporting { get; set; }

    /// <summary>Gets or sets the unhedged value in the reporting currency.</summary>
    public decimal? UnhedgedValueReporting { get; set; }

    /// <summary>Gets or sets the realised result in the reporting currency.</summary>
    public decimal? RealizedResult { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
