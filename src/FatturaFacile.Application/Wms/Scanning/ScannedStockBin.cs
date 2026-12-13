// <copyright file="ScannedStockBin.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The stock of one place.
/// </summary>
/// <param name="BinId">The bin.</param>
/// <param name="Barcode">The bin barcode.</param>
/// <param name="LotId">The lot.</param>
/// <param name="OnHand">The quantity on hand.</param>
/// <param name="Available">The free quantity.</param>
public sealed record ScannedStockBin(Guid BinId, string? Barcode, Guid? LotId, decimal OnHand, decimal Available);
