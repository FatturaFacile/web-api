// <copyright file="StockReservationLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The share of a <see cref="StockReservation"/> held on one stock record (table "stock_reservation_lines"), so the hold can be given back.
/// </summary>
/// <param name="stockReservationId">The reservation.</param>
/// <param name="stockQuantId">The stock record that holds the quantity.</param>
/// <param name="quantity">The quantity held on the stock record.</param>
public sealed class StockReservationLine(Guid stockReservationId, Guid stockQuantId, decimal quantity) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the reservation.
    /// </summary>
    public Guid StockReservationId { get; } = stockReservationId;

    /// <summary>
    /// Gets the stock record that holds the quantity.
    /// </summary>
    public Guid StockQuantId { get; } = stockQuantId;

    /// <summary>
    /// Gets the quantity held on the stock record.
    /// </summary>
    public decimal Quantity { get; private set; } = quantity;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Takes units off the line: they left the stock the reservation held.</summary>
    /// <param name="quantity">The units to take off; the line never goes below zero.</param>
    public void Consume(decimal quantity) => Quantity = Math.Max(0m, Quantity - quantity);
}
