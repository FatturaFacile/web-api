// <copyright file="SavePriceListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Creates a price list ("POST /api/v1/catalog/price-lists") or updates the supplied fields of one
/// ("PUT|PATCH /api/v1/catalog/price-lists/{id}"), like Laravel "StorePriceListRequest".
/// </summary>
/// <param name="Id">The list to update, or <see langword="null"/> to create one.</param>
public sealed record SavePriceListCommand(Guid? Id = null) : ICommand<PriceListDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the name (required on creation, at most 100 characters, unique per tenant).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the ISO 4217 currency (required on creation, three characters).
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets a value indicating whether this is a default list; a null value means no.
    /// </summary>
    public Optional<bool?> IsDefault { get; init; }

    /// <summary>
    /// Gets a value indicating whether the list is enabled; a null value means yes.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the first day of validity.
    /// </summary>
    public Optional<DateTime?> ValidFrom { get; init; }

    /// <summary>
    /// Gets the last day of validity; it needs a first day and cannot precede it.
    /// </summary>
    public Optional<DateTime?> ValidTo { get; init; }

    /// <summary>
    /// Gets the parent list; it must exist and, on update, must not create a loop.
    /// </summary>
    public Optional<Guid?> ParentPriceListId { get; init; }

    /// <summary>
    /// Gets the percentage added to the parent prices (-100 to 1000).
    /// </summary>
    public Optional<decimal?> PriceAdjustmentPercent { get; init; }

    /// <summary>
    /// Gets the code (at most 40 characters, unique per tenant).
    /// </summary>
    public Optional<string?> Code { get; init; }

    /// <summary>
    /// Gets the channel: "DEFAULT", "B2B", "RETAIL" or "ECOMMERCE"; a null value means "DEFAULT".
    /// </summary>
    public Optional<string?> Channel { get; init; }

    /// <summary>
    /// Gets the rounding mode: "NONE", "SWISS_005" or "HALF_UP_001"; a null value means "NONE".
    /// </summary>
    public Optional<string?> RoundingMode { get; init; }

    /// <summary>
    /// Gets the priority (-1000 to 1000); a null value means 0.
    /// </summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>
    /// Gets the items; when supplied they replace the stored ones, and null or an empty list removes them.
    /// </summary>
    public Optional<IReadOnlyList<PriceListItemInput>?> Items { get; init; }
}
