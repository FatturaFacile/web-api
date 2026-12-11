// <copyright file="GoodsReceivingTracking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// The lot, serial number and expiry of a part of a receipt line (table "goods_receiving_tracking").
/// </summary>
/// <param name="goodsReceiptLineId">The receipt line.</param>
/// <param name="quantity">The quantity of this lot or serial number.</param>
public sealed class GoodsReceivingTracking(Guid goodsReceiptLineId, decimal quantity) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of a lot number.</summary>
    public const int LotMaxLength = 80;

    /// <summary>The maximum length of a serial number.</summary>
    public const int SerialMaxLength = 120;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the receipt line.</summary>
    public Guid GoodsReceiptLineId { get; } = goodsReceiptLineId;

    /// <summary>Gets the lot number.</summary>
    public string? LotNumber { get; private set; }

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; private set; }

    /// <summary>Gets the expiration date.</summary>
    public DateOnly? ExpirationDate { get; private set; }

    /// <summary>Gets the manufacturing date.</summary>
    public DateOnly? ManufacturingDate { get; private set; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; } = quantity;

    /// <summary>Gets the storage location of this part.</summary>
    public Guid? StorageLocationId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the technical characteristics.
    /// </summary>
    /// <param name="lot">The lot number.</param>
    /// <param name="serial">The serial number.</param>
    /// <param name="expiration">The expiration date.</param>
    /// <param name="manufacturing">The manufacturing date.</param>
    /// <param name="storageLocationId">The storage location.</param>
    public void Describe(string? lot, string? serial, DateOnly? expiration, DateOnly? manufacturing, Guid? storageLocationId)
    {
        LotNumber = CatalogText.Optional(lot, LotMaxLength, nameof(lot));
        SerialNumber = CatalogText.Optional(serial, SerialMaxLength, nameof(serial));
        ExpirationDate = expiration;
        ManufacturingDate = manufacturing;
        StorageLocationId = storageLocationId;
    }
}
