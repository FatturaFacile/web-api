// <copyright file="StockReservation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A reservation of stock (table "stock_reservations"): a quantity of an item of a warehouse that is held for a document, like the
/// movement request of a customer. The held quantities of the stock records are in the <see cref="StockReservationLine"/> rows.
/// </summary>
/// <param name="stockItemId">The item.</param>
/// <param name="warehouseId">The warehouse.</param>
/// <param name="quantity">The reserved quantity.</param>
public sealed class StockReservation(Guid stockItemId, Guid warehouseId, decimal quantity) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a reservation that holds stock.
    /// </summary>
    public const string Active = "active";

    /// <summary>
    /// The status of a reservation whose stock was released.
    /// </summary>
    public const string Released = "released";

    /// <summary>
    /// The status of a reservation whose goods were shipped with a delivery note.
    /// </summary>
    public const string Fulfilled = "fulfilled";

    /// <summary>
    /// The maximum length of the type of the document a reservation is held for.
    /// </summary>
    public const int ReservedForTypeMaxLength = 255;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company of the reservation, if scoped.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Guid WarehouseId { get; } = warehouseId;

    /// <summary>
    /// Gets the lot the reservation is limited to, if any.
    /// </summary>
    public Guid? LotId { get; private set; }

    /// <summary>
    /// Gets the quantity.
    /// </summary>
    public decimal Quantity { get; } = quantity;

    /// <summary>
    /// Gets the table of the document the stock is held for.
    /// </summary>
    public string? ReservedForType { get; private set; }

    /// <summary>
    /// Gets the document the stock is held for.
    /// </summary>
    public Guid? ReservedForId { get; private set; }

    /// <summary>
    /// Gets the user who reserved the stock.
    /// </summary>
    public Guid? ReservedByUserId { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = Active;

    /// <summary>
    /// Gets the moment the reservation lapses, if it has an end.
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the reservation still holds stock.
    /// </summary>
    public bool IsActive => string.Equals(Status, Active, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Assigns the company.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the lot and the document the stock is held for.
    /// </summary>
    /// <param name="lotId">The lot.</param>
    /// <param name="reservedForType">The table of the document.</param>
    /// <param name="reservedForId">The document.</param>
    /// <param name="userId">The user who reserves.</param>
    public void HeldFor(Guid? lotId, string? reservedForType, Guid? reservedForId, Guid? userId)
    {
        LotId = lotId;
        ReservedForType = reservedForType;
        ReservedForId = reservedForId;
        ReservedByUserId = userId;
    }

    /// <summary>
    /// Sets the moment the reservation lapses.
    /// </summary>
    /// <param name="expiresAt">The UTC moment, or <see langword="null"/> for a reservation without end.</param>
    public void ExpireAt(DateTime? expiresAt) => ExpiresAt = expiresAt;

    /// <summary>
    /// Marks the reservation as released.
    /// </summary>
    public void Release() => Status = Released;

    /// <summary>
    /// Marks the reservation as fulfilled: its goods were shipped.
    /// </summary>
    public void Fulfil() => Status = Fulfilled;
}
