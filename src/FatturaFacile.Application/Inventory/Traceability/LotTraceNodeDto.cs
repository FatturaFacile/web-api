// <copyright file="LotTraceNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// One lot of the traceability tree, with the lots it was made from (backward) or the lots made from it (forward).
/// </summary>
/// <param name="LotId">The lot.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="LotLevel">The lot level ("raw_material" or "packaged").</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="SupplierLotNumber">The lot number of the supplier.</param>
/// <param name="ManufacturingDate">The manufacturing date.</param>
/// <param name="ProductionDate">The production date (the manufacturing date when it is not set).</param>
/// <param name="ExpirationDate">The expiration date.</param>
/// <param name="ReceivedAt">The day the lot was received.</param>
/// <param name="IsQuarantined">Whether the lot is quarantined.</param>
/// <param name="ComplianceStatus">The effective compliance status.</param>
/// <param name="BlockReason">The reason the lot is blocked.</param>
/// <param name="CoaReference">The certificate of analysis reference.</param>
/// <param name="HasCoa">Whether a certificate of analysis document is stored (never: the document store is not ported).</param>
/// <param name="QuantityConsumed">The quantity of the component that the parent lot consumed.</param>
/// <param name="ProductionOrderId">The production order of the link.</param>
/// <param name="Serials">The serial numbers of the lot.</param>
/// <param name="Deliveries">The deliveries that shipped the lot (forward only).</param>
/// <param name="Lots">The component lots (backward) or the derived lots (forward).</param>
public sealed record LotTraceNodeDto(
    Guid LotId,
    string LotNumber,
    string LotLevel,
    Guid StockItemId,
    string? Sku,
    string? ItemName,
    Guid? SupplierId,
    string? SupplierName,
    string? SupplierLotNumber,
    DateOnly? ManufacturingDate,
    DateOnly? ProductionDate,
    DateOnly? ExpirationDate,
    DateOnly? ReceivedAt,
    bool IsQuarantined,
    string ComplianceStatus,
    string? BlockReason,
    string? CoaReference,
    bool HasCoa,
    decimal? QuantityConsumed,
    Guid? ProductionOrderId,
    IReadOnlyList<LotTraceSerialDto> Serials,
    IReadOnlyList<LotTraceDeliveryDto> Deliveries,
    IReadOnlyList<LotTraceNodeDto> Lots);
