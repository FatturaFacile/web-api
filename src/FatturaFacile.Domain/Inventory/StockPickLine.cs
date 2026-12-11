// <copyright file="StockPickLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// One stop of a pick list (table "stock_pick_lines"): a quantity of an item (and lot) to take from a bin.
/// </summary>
/// <param name="stockPickListId">The pick list.</param>
/// <param name="stockItemId">The stock item.</param>
/// <param name="warehouseBinId">The bin to pick from.</param>
/// <param name="lotId">The lot, if the stock is lot tracked.</param>
/// <param name="quantityToPick">The quantity to pick.</param>
/// <param name="sequenceNumber">The position in the walk, from 1.</param>
public sealed class StockPickLine(Guid stockPickListId, Guid stockItemId, Guid warehouseBinId, Guid? lotId, decimal quantityToPick, int sequenceNumber)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a stop waiting to be picked.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// The status of a stop picked in full.
    /// </summary>
    public const string Picked = "picked";

    /// <summary>
    /// The status of a stop picked in part.
    /// </summary>
    public const string Shorted = "shorted";

    /// <summary>
    /// The status of a cancelled stop.
    /// </summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the pick list.
    /// </summary>
    public Guid StockPickListId { get; } = stockPickListId;

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the bin to pick from.
    /// </summary>
    public Guid WarehouseBinId { get; } = warehouseBinId;

    /// <summary>
    /// Gets the lot.
    /// </summary>
    public Guid? LotId { get; } = lotId;

    /// <summary>
    /// Gets the quantity to pick.
    /// </summary>
    public decimal QuantityToPick { get; } = quantityToPick;

    /// <summary>
    /// Gets the quantity picked.
    /// </summary>
    public decimal QuantityPicked { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = Pending;

    /// <summary>
    /// Gets the position in the walk, from 1.
    /// </summary>
    public int SequenceNumber { get; } = sequenceNumber;

    /// <summary>
    /// Gets the reservation the stop follows, if any.
    /// </summary>
    public Guid? StockReservationId { get; private set; }

    /// <summary>
    /// Gets the kit the item is a component of, if any.
    /// </summary>
    public Guid? KitProductId { get; private set; }

    /// <summary>
    /// Gets when the stop was picked.
    /// </summary>
    public DateTime? PickedAt { get; private set; }

    /// <summary>
    /// Gets the user that picked the stop.
    /// </summary>
    public Guid? PickedByUserId { get; private set; }

    /// <summary>
    /// Gets the bin the picked goods were taken to.
    /// </summary>
    public Guid? DestinationBinId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the reservation the stop follows and the kit its item belongs to.
    /// </summary>
    /// <param name="stockReservationId">The reservation.</param>
    /// <param name="kitProductId">The kit.</param>
    public void Trace(Guid? stockReservationId, Guid? kitProductId)
    {
        StockReservationId = stockReservationId;
        KitProductId = kitProductId;
    }

    /// <summary>
    /// Closes the stop with what was picked.
    /// </summary>
    /// <param name="quantityPicked">The quantity picked.</param>
    /// <param name="destinationBinId">The bin the goods went to, if any.</param>
    /// <param name="userId">The picker.</param>
    /// <param name="at">The time.</param>
    public void Confirm(decimal quantityPicked, Guid? destinationBinId, Guid? userId, DateTime at)
    {
        QuantityPicked = quantityPicked;
        Status = quantityPicked < QuantityToPick ? Shorted : Picked;
        PickedAt = at;
        PickedByUserId = userId;
        DestinationBinId = quantityPicked > 0m ? destinationBinId : null;
    }

    /// <summary>
    /// Cancels the stop.
    /// </summary>
    public void Cancel() => Status = Cancelled;
}
