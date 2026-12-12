// <copyright file="WeighbridgeTicketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// A weighing ticket.
/// </summary>
/// <param name="Id">The ticket.</param>
/// <param name="TicketNumber">The number.</param>
/// <param name="WeighbridgeVehicleId">The vehicle card.</param>
/// <param name="ContactId">The customer or supplier.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="Direction">The direction.</param>
/// <param name="Status">The status.</param>
/// <param name="FirstWeightKg">The first weight.</param>
/// <param name="FirstWeighedAt">When the first weight was taken.</param>
/// <param name="SecondWeightKg">The second weight.</param>
/// <param name="SecondWeighedAt">When the second weight was taken.</param>
/// <param name="UsedStoredTare">Whether the second weight is the stored tare.</param>
/// <param name="GrossKg">The gross weight.</param>
/// <param name="TareKg">The tare.</param>
/// <param name="NetKg">The net weight.</param>
/// <param name="DeliveryNoteItemId">The delivery note line it was billed on.</param>
/// <param name="BillingUom">The billing unit.</param>
/// <param name="DensityKgM3">The density used.</param>
/// <param name="BilledQuantity">The quantity billed.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it last changed.</param>
public sealed record WeighbridgeTicketDto(
    Guid Id,
    string TicketNumber,
    Guid WeighbridgeVehicleId,
    Guid? ContactId,
    Guid? StockItemId,
    string Direction,
    string Status,
    decimal FirstWeightKg,
    DateTime FirstWeighedAt,
    decimal? SecondWeightKg,
    DateTime? SecondWeighedAt,
    bool UsedStoredTare,
    decimal? GrossKg,
    decimal? TareKg,
    decimal? NetKg,
    Guid? DeliveryNoteItemId,
    string? BillingUom,
    decimal? DensityKgM3,
    decimal? BilledQuantity,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Presents a ticket.
    /// </summary>
    /// <param name="t">The ticket.</param>
    /// <returns>The DTO.</returns>
    public static WeighbridgeTicketDto From(WeighbridgeTicket t)
    {
        ArgumentNullException.ThrowIfNull(t);
        return new WeighbridgeTicketDto(
            t.Id,
            t.TicketNumber,
            t.VehicleId,
            t.ContactId,
            t.StockItemId,
            t.Direction,
            t.Status,
            t.FirstWeightKg,
            t.FirstWeighedAt,
            t.SecondWeightKg,
            t.SecondWeighedAt,
            t.UsedStoredTare,
            t.GrossKg,
            t.TareKg,
            t.NetKg,
            t.DeliveryNoteItemId,
            t.BillingUom,
            t.DensityKgM3,
            t.BilledQuantity,
            t.CreatedAt,
            t.UpdatedAt);
    }
}
