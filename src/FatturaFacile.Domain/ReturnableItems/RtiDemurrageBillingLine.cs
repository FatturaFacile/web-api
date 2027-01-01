// <copyright file="RtiDemurrageBillingLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>One line of a billing.</summary>
public sealed class RtiDemurrageBillingLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the billing id.</summary>
    public Guid BillingId { get; set; }

    /// <summary>Gets or sets the movement id.</summary>
    public Guid? MovementId { get; set; }

    /// <summary>Gets or sets the allocation id.</summary>
    public Guid? AllocationId { get; set; }

    /// <summary>Gets or sets the unit id.</summary>
    public Guid? UnitId { get; set; }

    /// <summary>Gets or sets the container type id.</summary>
    public Guid ContainerTypeId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the days held.</summary>
    public int DaysHeld { get; set; }

    /// <summary>Gets or sets the free days deducted.</summary>
    public int FreeDaysDeducted { get; set; }

    /// <summary>Gets or sets the billable days.</summary>
    public int BillableDays { get; set; }

    /// <summary>Gets or sets the daily rate.</summary>
    public decimal DailyRate { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; } = 1m;

    /// <summary>Gets or sets the line total.</summary>
    public decimal LineTotal { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
