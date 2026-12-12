// <copyright file="SlottingPickCount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// The picks of an item over the analysed period.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Picks">The stock movements that took the item out of a bin.</param>
public sealed record SlottingPickCount(Guid StockItemId, int Picks);
