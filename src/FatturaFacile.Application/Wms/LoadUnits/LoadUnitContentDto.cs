// <copyright file="LoadUnitContentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// A line of a load unit.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="LotId">The lot.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record LoadUnitContentDto(Guid StockItemId, string? Sku, string? Name, Guid? LotId, string? LotNumber, decimal Quantity);
