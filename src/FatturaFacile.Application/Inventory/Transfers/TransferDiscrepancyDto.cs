// <copyright file="TransferDiscrepancyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// A shortage or damage that a transfer order was received with (the legacy "TransferOrderResource::discrepancy"). The "stock_*"
/// properties repeat the order and the line for the clients of the legacy wms routes.
/// </summary>
/// <param name="Id">The discrepancy.</param>
/// <param name="TransferOrderId">The transfer order.</param>
/// <param name="StockTransferOrderId">The transfer order (legacy name).</param>
/// <param name="TransferOrderLineId">The line of the order.</param>
/// <param name="StockTransferOrderLineId">The line of the order (legacy name).</param>
/// <param name="StockItemId">The item.</param>
/// <param name="DiscrepancyQty">The quantity that is missing or damaged (four decimals).</param>
/// <param name="ShortageQty">The part of it that never arrived (four decimals).</param>
/// <param name="DamageQty">The part of it that arrived damaged (four decimals).</param>
/// <param name="DiscrepancyReason">The reason the receiver gave, if any.</param>
/// <param name="Status">"pending_approval" until a manager resolves it, then the resolution.</param>
/// <param name="ResolvedBy">The manager that resolved it, if it was resolved.</param>
/// <param name="ResolvedAt">When it was resolved (UTC), if it was.</param>
public sealed record TransferDiscrepancyDto(
    Guid Id,
    Guid TransferOrderId,
    Guid StockTransferOrderId,
    Guid TransferOrderLineId,
    Guid StockTransferOrderLineId,
    Guid StockItemId,
    string DiscrepancyQty,
    string ShortageQty,
    string DamageQty,
    string? DiscrepancyReason,
    string Status,
    Guid? ResolvedBy,
    DateTime? ResolvedAt)
{
    /// <summary>
    /// Builds the resource of a discrepancy.
    /// </summary>
    /// <param name="discrepancy">The discrepancy.</param>
    /// <returns>The resource.</returns>
    public static TransferDiscrepancyDto From(TransferDiscrepancy discrepancy)
    {
        ArgumentNullException.ThrowIfNull(discrepancy);
        return new TransferDiscrepancyDto(
            discrepancy.Id,
            discrepancy.TransferOrderId,
            discrepancy.TransferOrderId,
            discrepancy.TransferOrderLineId,
            discrepancy.TransferOrderLineId,
            discrepancy.StockItemId,
            Four(discrepancy.DiscrepancyQty),
            Four(discrepancy.ShortageQty),
            Four(discrepancy.DamageQty),
            discrepancy.DiscrepancyReason,
            discrepancy.Status,
            discrepancy.ResolvedBy,
            discrepancy.ResolvedAt);
    }

    private static string Four(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);
}
