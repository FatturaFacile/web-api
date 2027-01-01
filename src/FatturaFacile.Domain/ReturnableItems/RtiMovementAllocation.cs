// <copyright file="RtiMovementAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>The slice of an outbound movement closed by a return; the days held of the slice are the days charged.</summary>
public sealed class RtiMovementAllocation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the outbound movement id.</summary>
    public Guid OutboundMovementId { get; set; }

    /// <summary>Gets or sets the return movement id.</summary>
    public Guid ReturnMovementId { get; set; }

    /// <summary>Gets or sets the container type id.</summary>
    public Guid ContainerTypeId { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the outbound on.</summary>
    public DateOnly OutboundOn { get; set; }

    /// <summary>Gets or sets the returned on.</summary>
    public DateOnly ReturnedOn { get; set; }

    /// <summary>Gets or sets the days held.</summary>
    public int DaysHeld { get; set; }

    /// <summary>Gets or sets the already billed days.</summary>
    public int AlreadyBilledDays { get; set; }

    /// <summary>Gets or sets the billing id.</summary>
    public Guid? BillingId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
