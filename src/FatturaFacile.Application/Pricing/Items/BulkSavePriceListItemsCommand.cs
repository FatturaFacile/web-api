// <copyright file="BulkSavePriceListItemsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// Creates or updates items by (product, minimum quantity, validity start) in one transaction
/// ("POST /api/v1/pricing/price-lists/{listId}/items/bulk").
/// </summary>
/// <param name="ListId">The price list.</param>
public sealed record BulkSavePriceListItemsCommand(Guid ListId) : ICommand<BulkPriceListItemsResultDto>, ITransactionalRequest
{
    /// <summary>The most rows a request may carry.</summary>
    public const int MaxRows = 1000;

    /// <summary>Gets the rows (1 to 1000).</summary>
    public Optional<IReadOnlyList<PriceListItemFields>?> Items { get; init; }

    /// <summary>Gets the reason recorded in the price history, "bulk update" when missing (at most 255 characters).</summary>
    public Optional<string?> Reason { get; init; }
}
