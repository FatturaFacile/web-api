// <copyright file="WarehouseZone.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A zone of a warehouse (table "warehouse_zones"), the top of the location tree zone, aisle, rack, bin.
/// </summary>
/// <param name="warehouseId">The warehouse.</param>
/// <param name="code">The code (at most 50 characters, unique per warehouse).</param>
/// <param name="name">The name (at most 100 characters).</param>
public sealed class WarehouseZone(Guid warehouseId, string code, string name) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a code.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of a name.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <summary>
    /// The default zone type.
    /// </summary>
    public const string StorageType = "storage";

    /// <summary>
    /// The zone types from which stock cannot be allocated.
    /// </summary>
    public static readonly IReadOnlyList<string> BlockedTypes = ["quarantine", "transit", "scrap_expired"];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Guid WarehouseId { get; } = warehouseId;

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; } = code;

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = name;

    /// <summary>
    /// Gets the zone type: "receiving", "storage", "picking", "packing", "shipping", "quarantine", ...
    /// </summary>
    public string ZoneType { get; private set; } = StorageType;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Renames the zone.
    /// </summary>
    /// <param name="name">The new name (at most 100 characters).</param>
    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    /// <summary>
    /// Sets the zone type.
    /// </summary>
    /// <param name="zoneType">The zone type.</param>
    public void SetType(string zoneType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zoneType);
        ZoneType = zoneType;
    }
}
