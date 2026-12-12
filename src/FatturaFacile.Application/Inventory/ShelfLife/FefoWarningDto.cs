// <copyright file="FefoWarningDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// An item an allocation could not cover.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Code">"stock_fails_shelf_life" when stock exists that fails the agreement, else "insufficient_stock".</param>
/// <param name="Shortage">The quantity that is missing (four decimals).</param>
public sealed record FefoWarningDto(Guid StockItemId, string Code, [property: JsonPropertyName("short")] string Shortage);
