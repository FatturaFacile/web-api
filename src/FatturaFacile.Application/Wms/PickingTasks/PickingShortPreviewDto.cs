// <copyright file="PickingShortPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>What a short pick would post.</summary>
/// <param name="BinId">The bin.</param>
/// <param name="BinCode">The code of the bin.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The code of the item.</param>
/// <param name="QuantityRequested">The quantity to take.</param>
/// <param name="QuantityPicked">The quantity found.</param>
/// <param name="QuantityShort">The quantity not found.</param>
/// <param name="BookOnHand">The book stock of the bin.</param>
/// <param name="BookReserved">The units reserved in the bin.</param>
/// <param name="AdjustmentQuantity">The correction of the book stock, negative.</param>
/// <param name="BookAfter">The book stock left after the pick and the correction.</param>
public sealed record PickingShortPreviewDto(
    Guid BinId,
    string? BinCode,
    Guid StockItemId,
    string? Sku,
    decimal QuantityRequested,
    decimal QuantityPicked,
    decimal QuantityShort,
    decimal BookOnHand,
    decimal BookReserved,
    decimal AdjustmentQuantity,
    decimal BookAfter);
