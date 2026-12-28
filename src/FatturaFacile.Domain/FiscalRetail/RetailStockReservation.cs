// <copyright file="RetailStockReservation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>Stock held for a sales channel so the other channels cannot sell it.</summary>
public sealed class RetailStockReservation : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the warehouse; empty for any warehouse.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = RetailStockReservationStatuses.Active;

    /// <summary>Gets or sets the order reference of the channel.</summary>
    public string Reference { get; set; } = string.Empty;

    /// <summary>Gets or sets when the hold ends on its own (UTC); empty until committed or released.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
