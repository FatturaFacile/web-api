// <copyright file="StockSerialNumber.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A serial number of a stock item (table "stock_serial_numbers"). This is the part of the legacy table the inventory slices
/// need so far (identity, status and position); the serial slice extends it.
/// </summary>
/// <param name="stockItemId">The stock item.</param>
/// <param name="serialNumber">The serial number (at most 100 characters, unique per item and tenant).</param>
public sealed class StockSerialNumber(Guid stockItemId, string serialNumber) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a serial number.
    /// </summary>
    public const int SerialNumberMaxLength = 100;

    /// <summary>
    /// The status of a serial number that is in stock.
    /// </summary>
    public const string InStock = "in_stock";

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the serial number.
    /// </summary>
    public string SerialNumber { get; } = serialNumber;

    /// <summary>
    /// Gets the status: "in_stock", "reserved", "delivered", "installed" or "scrapped".
    /// </summary>
    public string Status { get; private set; } = InStock;

    /// <summary>
    /// Gets the bin the serial number is in, if any.
    /// </summary>
    public Guid? CurrentWarehouseBinId { get; private set; }

    /// <summary>
    /// Gets the lot, if any.
    /// </summary>
    public Guid? LotId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the status and the position of the serial number.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="binId">The bin.</param>
    /// <param name="lotId">The lot.</param>
    public void Place(string status, Guid? binId, Guid? lotId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        Status = status;
        CurrentWarehouseBinId = binId;
        LotId = lotId;
    }
}
