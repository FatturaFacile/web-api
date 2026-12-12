// <copyright file="FefoCandidate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// A stock record that can be shipped, with the lot it holds and what is left of its shelf life.
/// </summary>
/// <param name="Quant">The stock record.</param>
/// <param name="Lot">The lot, if the record is lot tracked.</param>
/// <param name="Assessment">The shelf life of the lot on the reference day, if the record is lot tracked.</param>
/// <param name="Available">The quantity that is not held.</param>
/// <param name="BinCode">The code of the bin.</param>
public sealed record FefoCandidate(StockQuant Quant, StockLot? Lot, ShelfLifeAssessment? Assessment, decimal Available, string BinCode);
