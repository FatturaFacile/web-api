// <copyright file="PurchaseReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// A goods receipt note as the receipt resource of the procurement module shows it (the lines are left out when the receipt
/// is embedded in an order, as Laravel does).
/// </summary>
/// <param name="Id">The receipt.</param>
/// <param name="ReceiptNumber">The number of the receipt.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="SupplierDeliveryNoteRef">The delivery note of the supplier.</param>
/// <param name="ReceivedDate">The day the goods arrived.</param>
/// <param name="ReceivedByUserId">The user who received the goods.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="InspectionRequired">Whether the goods wait for an inspection.</param>
/// <param name="InspectionStatus">The inspection status.</param>
/// <param name="InspectedAt">When the goods were inspected.</param>
/// <param name="LandedCostAmount">The landed cost (two decimals).</param>
/// <param name="CreatedAt">When the receipt was created.</param>
/// <param name="Lines">The lines, or <see langword="null"/> when they are not loaded.</param>
public sealed record PurchaseReceiptDto(
    Guid Id,
    string ReceiptNumber,
    Guid PurchaseOrderId,
    string? SupplierDeliveryNoteRef,
    DateOnly ReceivedDate,
    Guid ReceivedByUserId,
    Guid? WarehouseId,
    bool InspectionRequired,
    string? InspectionStatus,
    DateTime? InspectedAt,
    string LandedCostAmount,
    DateTime? CreatedAt,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PurchaseReceiptLineDto>? Lines = null);
