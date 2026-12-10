// <copyright file="WarehouseRack.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A rack of a warehouse aisle (table "warehouse_racks").
/// </summary>
/// <param name="warehouseAisleId">The aisle.</param>
/// <param name="code">The code (at most 50 characters, unique per aisle).</param>
public sealed class WarehouseRack(Guid warehouseAisleId, string code) : BaseEnterpriseEntity, ITenantEntity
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
    /// Gets the aisle.
    /// </summary>
    public Guid WarehouseAisleId { get; } = warehouseAisleId;

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; } = code;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
