// <copyright file="CoProductShare.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The share of a co-product.</summary>
/// <param name="ItemId">The co-product.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="SharePercentage">The share.</param>
/// <param name="AllocatedCost">The allocated cost.</param>
/// <param name="UnitCost">The unit cost.</param>
public sealed record CoProductShare(
    Guid ItemId,
    decimal Quantity,
    decimal SharePercentage,
    decimal AllocatedCost,
    decimal UnitCost);
