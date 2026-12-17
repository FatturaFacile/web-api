// <copyright file="CoProductReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>A co-product received into stock at its allocated cost.</summary>
/// <param name="ItemId">The co-product.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="AllocatedCost">The cost taken out of work in progress.</param>
/// <param name="UnitCost">The unit cost.</param>
public sealed record CoProductReceipt(
    Guid ItemId,
    decimal Quantity,
    decimal AllocatedCost,
    decimal UnitCost);
