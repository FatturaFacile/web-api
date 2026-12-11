// <copyright file="GoodsReceivingHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// The delivery figures of a goods receipt header.
/// </summary>
/// <param name="SupplierDdtNumber">The number of the supplier delivery note.</param>
/// <param name="SupplierDdtDate">The date of the supplier delivery note.</param>
/// <param name="PhysicalArrivalDate">The day the goods arrived.</param>
/// <param name="CarrierName">The carrier name.</param>
/// <param name="TrackingNumber">The carrier tracking number.</param>
/// <param name="PackageCount">The number of packages.</param>
/// <param name="PackageCondition">The condition of the packages.</param>
/// <param name="PackageConditionNotes">The notes on the condition of the packages.</param>
/// <param name="Notes">The notes.</param>
public sealed record GoodsReceivingHeader(
    string SupplierDdtNumber,
    DateOnly? SupplierDdtDate,
    DateOnly PhysicalArrivalDate,
    string? CarrierName,
    string? TrackingNumber,
    int PackageCount,
    string PackageCondition,
    string? PackageConditionNotes,
    string? Notes);
