// <copyright file="MaterialVarianceInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>A material line to decompose.</summary>
/// <param name="Key">The line key.</param>
/// <param name="ItemId">The item.</param>
/// <param name="StandardQuantity">The standard quantity for the output.</param>
/// <param name="StandardPrice">The standard price.</param>
/// <param name="ActualQuantity">The actual quantity.</param>
/// <param name="ActualCost">The actual cost.</param>
/// <param name="PlannedScrapQuantity">The planned scrap.</param>
/// <param name="ActualScrapQuantity">The actual scrap.</param>
public sealed record MaterialVarianceInput(
    string Key,
    Guid? ItemId,
    decimal StandardQuantity,
    decimal StandardPrice,
    decimal ActualQuantity,
    decimal ActualCost,
    decimal PlannedScrapQuantity,
    decimal ActualScrapQuantity);
