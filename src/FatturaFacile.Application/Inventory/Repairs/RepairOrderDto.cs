// <copyright file="RepairOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// A repair order (the legacy "RepairOrder" model); the detail also carries its spare parts and its serial number.
/// </summary>
/// <param name="Id">The repair.</param>
/// <param name="RepairNumber">The number of the repair.</param>
/// <param name="StockSerialNumberId">The serial number that is repaired.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="PurchaseValue">The purchase value copied at the intake.</param>
/// <param name="PurchaseCurrency">The currency of the purchase value.</param>
/// <param name="IsUnderWarranty">Whether the warranty covered the intake.</param>
/// <param name="Status">The status.</param>
/// <param name="FaultDescription">The fault the customer reports.</param>
/// <param name="Diagnosis">The diagnosis.</param>
/// <param name="Resolution">The resolution.</param>
/// <param name="LabourAmount">The labour amount.</param>
/// <param name="PartsAmount">The cost of the spare parts.</param>
/// <param name="ReceivedAt">When the item was received.</param>
/// <param name="DeliveredAt">When the item was handed back.</param>
/// <param name="InvoiceId">The sales invoice of the repair.</param>
/// <param name="InvoicedAt">When the repair was invoiced.</param>
/// <param name="CreatedBy">The user that opened the repair.</param>
/// <param name="CreatedAt">When the repair was created.</param>
/// <param name="UpdatedAt">When the repair last changed.</param>
/// <param name="Lines">The spare parts; only in the detail.</param>
/// <param name="Serial">The serial number; only in the detail.</param>
public sealed record RepairOrderDto(
    Guid Id,
    string RepairNumber,
    Guid StockSerialNumberId,
    Guid StockItemId,
    Guid ContactId,
    decimal? PurchaseValue,
    string? PurchaseCurrency,
    bool IsUnderWarranty,
    string Status,
    string FaultDescription,
    string? Diagnosis,
    string? Resolution,
    decimal LabourAmount,
    decimal PartsAmount,
    DateTime ReceivedAt,
    DateTime? DeliveredAt,
    Guid? InvoiceId,
    DateTime? InvoicedAt,
    Guid? CreatedBy,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<RepairOrderLineDto>? Lines = null,
    RepairSerialRefDto? Serial = null)
{
    /// <summary>
    /// Maps a repair.
    /// </summary>
    /// <param name="order">The repair.</param>
    /// <param name="lines">The spare parts, for the detail.</param>
    /// <param name="serial">The serial number, for the detail.</param>
    /// <returns>The DTO.</returns>
    public static RepairOrderDto From(RepairOrder order, IReadOnlyList<RepairOrderLineDto>? lines = null, RepairSerialRefDto? serial = null)
    {
        ArgumentNullException.ThrowIfNull(order);
        return new RepairOrderDto(
            order.Id,
            order.RepairNumber,
            order.StockSerialNumberId,
            order.StockItemId,
            order.ContactId,
            order.PurchaseValue,
            order.PurchaseCurrency,
            order.IsUnderWarranty,
            order.Status,
            order.FaultDescription,
            order.Diagnosis,
            order.Resolution,
            order.LabourAmount,
            order.PartsAmount,
            order.ReceivedAt,
            order.DeliveredAt,
            order.InvoiceId,
            order.InvoicedAt,
            order.CreatedBy,
            order.CreatedAt,
            order.UpdatedAt,
            lines,
            serial);
    }
}
