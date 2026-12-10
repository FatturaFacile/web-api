// <copyright file="SavePriceListItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// Adds an item to a price list (no <see cref="Id"/>) or updates one ("POST" on
/// "/api/v1/pricing/price-lists/{listId}/items", "PUT" on ".../items/{id}"); on an update the omitted fields keep their value.
/// The change is written in the price history.
/// </summary>
/// <param name="ListId">The price list.</param>
/// <param name="Id">The item to update, or <see langword="null"/> to add one.</param>
public sealed record SavePriceListItemCommand(Guid ListId, Guid? Id = null) : ICommand<PriceListItemDto>, ITransactionalRequest
{
    /// <summary>Gets the fields of the item.</summary>
    public PriceListItemFields Fields { get; init; } = new();

    /// <summary>Gets the reason of the change, recorded in the price history (at most 255 characters).</summary>
    public Optional<string?> Reason { get; init; }
}
