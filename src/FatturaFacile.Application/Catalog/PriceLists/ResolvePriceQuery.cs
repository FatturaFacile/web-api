// <copyright file="ResolvePriceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Resolves the unit price of a product, like Laravel "ResolvePriceRequest" and "PriceResolver::resolve".
/// </summary>
public sealed record ResolvePriceQuery : IQuery<ResolvedPriceDto>
{
    /// <summary>
    /// Gets the product (required, must exist).
    /// </summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>
    /// Gets the contact whose assigned price list is tried first (must exist).
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the quantity (greater than 0); 1 when missing.
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the date prices and lists must be valid on; today when missing.
    /// </summary>
    public Optional<DateTime?> Date { get; init; }

    /// <summary>
    /// Gets the list the search starts from when it is usable on the date (the sales price determination names one; the
    /// "resolve-price" endpoint does not read it); otherwise the list of the contact, then the default list.
    /// </summary>
    public Optional<Guid?> PriceListId { get; init; }
}
