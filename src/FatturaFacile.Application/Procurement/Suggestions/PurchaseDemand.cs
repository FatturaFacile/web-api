// <copyright file="PurchaseDemand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// A quantity of an item that has to be bought, as seen by a demand source (a reorder rule, the planned orders of the MRP).
/// </summary>
/// <param name="Source">The demand source (see <see cref="FatturaFacile.Domain.Procurement.PurchaseSuggestionSources"/>).</param>
/// <param name="SourceId">The record of the source; one open suggestion exists per source record.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="WarehouseId">The warehouse that needs the item.</param>
/// <param name="Sku">The internal SKU of the item, matched against the supplier catalogue.</param>
/// <param name="Description">The description of the item.</param>
/// <param name="Quantity">The quantity to buy.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="RequiredBy">The day the goods are needed.</param>
/// <param name="PreferredSupplierId">The supplier to prefer when it has a valid offer.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat value that mirrors the columns of the suggestion.")]
public sealed record PurchaseDemand(
    string Source,
    string SourceId,
    Guid StockItemId,
    Guid? WarehouseId,
    string Sku,
    string Description,
    decimal Quantity,
    string? Uom,
    DateOnly? RequiredBy,
    Guid? PreferredSupplierId);
