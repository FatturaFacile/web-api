// <copyright file="LotRecallReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// The regulatory recall dossier of a lot: the lot and every lot made from it, where their stock is and which serial numbers
/// they carry.
/// </summary>
/// <param name="LotId">The lot.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="CoaReference">The certificate of analysis reference.</param>
/// <param name="Quarantined">Whether the lot is quarantined (or was just put in quarantine by the recall).</param>
/// <param name="ComplianceStatus">The effective compliance status.</param>
/// <param name="BlockReason">The reason the lot is blocked.</param>
/// <param name="BlockedAt">When the lot was blocked.</param>
/// <param name="GeneratedAt">When the dossier was generated.</param>
/// <param name="AffectedLots">The affected lots.</param>
/// <param name="Customers">The affected customers.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Kpis">The key figures.</param>
/// <param name="WarehouseBreakdown">The stock of the affected lots per bin.</param>
/// <param name="CustomerDeliveries">The deliveries to customers.</param>
/// <param name="AffectedSerials">The affected serial numbers.</param>
public sealed record LotRecallReportDto(
    Guid LotId,
    string LotNumber,
    string? Sku,
    string? ItemName,
    string? SupplierName,
    string? CoaReference,
    bool Quarantined,
    string ComplianceStatus,
    string? BlockReason,
    DateTime? BlockedAt,
    DateTime GeneratedAt,
    IReadOnlyList<LotRecallLotDto> AffectedLots,
    IReadOnlyList<LotRecallCustomerDto> Customers,
    LotRecallTotalsDto Totals,
    LotRecallKpisDto Kpis,
    IReadOnlyList<LotRecallBreakdownRowDto> WarehouseBreakdown,
    IReadOnlyList<LotRecallDeliveryDto> CustomerDeliveries,
    IReadOnlyList<LotRecallSerialDto> AffectedSerials);
