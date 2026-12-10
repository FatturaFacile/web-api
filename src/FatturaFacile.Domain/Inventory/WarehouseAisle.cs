// <copyright file="WarehouseAisle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// An aisle of a warehouse zone (table "warehouse_aisles").
/// </summary>
/// <param name="warehouseZoneId">The zone.</param>
/// <param name="code">The code (at most 50 characters, unique per zone).</param>
public sealed class WarehouseAisle(Guid warehouseZoneId, string code) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a code.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the zone.
    /// </summary>
    public Guid WarehouseZoneId { get; } = warehouseZoneId;

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; } = code;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
