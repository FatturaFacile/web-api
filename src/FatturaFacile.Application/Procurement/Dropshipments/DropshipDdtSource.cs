// <copyright file="DropshipDdtSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// What the custom transport document of a dropshipment is built from.
/// </summary>
/// <param name="Number">The number of the document.</param>
/// <param name="IssuedOn">The day of issue.</param>
/// <param name="Tenant">The tenant that sends, or <see langword="null"/>.</param>
/// <param name="Order">The supplier order.</param>
/// <param name="Supplier">The supplier, or <see langword="null"/>.</param>
/// <param name="Dropship">The dropshipment.</param>
/// <param name="Lines">The lines of the order.</param>
public sealed record DropshipDdtSource(
    string Number,
    DateOnly IssuedOn,
    Tenant? Tenant,
    PurchaseOrder Order,
    Supplier? Supplier,
    PurchaseOrderDropship Dropship,
    IReadOnlyList<PurchaseOrderLine> Lines);
