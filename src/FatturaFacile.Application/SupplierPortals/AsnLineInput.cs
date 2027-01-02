// <copyright file="AsnLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// A shipped line of a notice.
/// </summary>
/// <param name="PurchaseOrderLineId">The order line.</param>
/// <param name="QuantityShipped">The shipped quantity.</param>
/// <param name="SupplierLotNumber">The supplier's lot number.</param>
/// <param name="ProductionDate">The production date of the lot.</param>
/// <param name="LotExpiryDate">The expiry date of the lot.</param>
/// <param name="Notes">Free notes.</param>
public sealed record AsnLineInput(
    Guid? PurchaseOrderLineId,
    decimal? QuantityShipped,
    string? SupplierLotNumber,
    DateOnly? ProductionDate,
    DateOnly? LotExpiryDate,
    string? Notes);
