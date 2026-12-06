// <copyright file="PurchaseOrderInputs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builds valid purchase order inputs for the validator tests.
/// </summary>
public static class PurchaseOrderInputs
{
    public static Optional<IReadOnlyList<PurchaseOrderLineInput>?> Lines(params PurchaseOrderLineInput[] items) => new(items);

    public static PurchaseOrderLineInput ValidLine() => new() { Description = "Bolts", QuantityOrdered = 1m, UnitPrice = 2m };

    public static PurchaseOrderInput Valid(Guid supplier) => new()
    {
        SupplierId = ProcurementOpt.G(supplier),
        OrderDate = ProcurementOpt.Day("2026-12-01"),
        ExpectedDeliveryDate = ProcurementOpt.Day("2026-12-15"),
        Lines = Lines(ValidLine()),
    };
}
