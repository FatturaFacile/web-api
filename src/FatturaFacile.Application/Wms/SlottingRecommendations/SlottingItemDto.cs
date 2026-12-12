// <copyright file="SlottingItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// The stock item of a slotting recommendation (Laravel "stockItem:id,sku,name").
/// </summary>
/// <param name="Id">The stock item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
public sealed record SlottingItemDto(Guid Id, string Sku, string Name);
