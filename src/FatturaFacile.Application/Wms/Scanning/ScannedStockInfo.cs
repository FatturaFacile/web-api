// <copyright file="ScannedStockInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The stock behind a scanned item.
/// </summary>
/// <param name="OnHand">The quantity on hand.</param>
/// <param name="Reserved">The reserved quantity.</param>
/// <param name="Available">The free quantity.</param>
/// <param name="Bins">The ten fullest places.</param>
public sealed record ScannedStockInfo(decimal OnHand, decimal Reserved, decimal Available, IReadOnlyList<ScannedStockBin> Bins);
