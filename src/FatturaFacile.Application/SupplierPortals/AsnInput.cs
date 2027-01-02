// <copyright file="AsnInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The content of a shipping notice, as the supplier sends it to create or replace a draft.
/// </summary>
/// <param name="PurchaseOrderId">The order of the notice; only on creation.</param>
/// <param name="SupplierDdtNumber">The number of the supplier's delivery note.</param>
/// <param name="SupplierDdtDate">The date of the supplier's delivery note.</param>
/// <param name="ShipDate">The day the goods leave.</param>
/// <param name="ExpectedArrivalDate">The day the goods should arrive.</param>
/// <param name="CarrierName">The carrier.</param>
/// <param name="TrackingNumber">The tracking number of the carrier.</param>
/// <param name="PackagesCount">The number of packages.</param>
/// <param name="GrossWeightKg">The gross weight in kilograms.</param>
/// <param name="Notes">Free notes.</param>
/// <param name="Lines">The shipped lines.</param>
/// <param name="LogisticUnits">The pallets and boxes.</param>
public sealed record AsnInput(
    Guid? PurchaseOrderId,
    string? SupplierDdtNumber,
    DateOnly? SupplierDdtDate,
    DateOnly? ShipDate,
    DateOnly? ExpectedArrivalDate,
    string? CarrierName,
    string? TrackingNumber,
    int? PackagesCount,
    decimal? GrossWeightKg,
    string? Notes,
    IReadOnlyList<AsnLineInput>? Lines,
    IReadOnlyList<AsnUnitInput>? LogisticUnits);
