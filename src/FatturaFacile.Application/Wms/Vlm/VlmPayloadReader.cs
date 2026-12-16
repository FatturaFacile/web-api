// <copyright file="VlmPayloadReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// Copies what the gateway needs to know about the goods of a request (the SKU and the lot code), so the request stays readable if
/// the item changes.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="lots">The lots.</param>
public sealed class VlmPayloadReader(IRepository<StockItem> items, IRepository<StockLot> lots)
{
    /// <summary>Reads the payload of a request.</summary>
    /// <param name="stockItemId">The stock item, if any.</param>
    /// <param name="lotId">The lot, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The JSON object, or null when there are no goods.</returns>
    public async Task<string?> ReadAsync(Guid? stockItemId, Guid? lotId, CancellationToken cancellationToken)
    {
        var payload = new JsonObject();
        if (stockItemId is { } itemId && await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) is { } item)
        {
            payload["sku"] = item.Sku;
        }

        if (lotId is { } id && await lots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } lot)
        {
            payload["lot_code"] = lot.LotNumber;
        }

        return payload.Count == 0 ? null : payload.ToJsonString();
    }
}
