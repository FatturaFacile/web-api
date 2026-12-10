// <copyright file="CreateProductVariantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Creates one variant of a parent product. The SKU is generated from the attributes when omitted and the price defaults to
/// the price of the parent.
/// </summary>
/// <param name="ParentId">The parent product.</param>
public sealed record CreateProductVariantCommand(Guid ParentId) : ICommand<ProductVariantDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the SKU (at most 50 characters, unique per tenant).
    /// </summary>
    public Optional<string?> Sku { get; init; }

    /// <summary>
    /// Gets the attributes: one to five option values (size, colour, ...) and optionally the "discontinue_on_zero_stock" flag.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> Attributes { get; init; }

    /// <summary>
    /// Gets the top-level "discontinue_on_zero_stock" flag.
    /// </summary>
    public Optional<bool?> DiscontinueOnZeroStock { get; init; }

    /// <summary>
    /// Gets the sale price (not negative); the price of the parent when absent.
    /// </summary>
    public Optional<decimal?> Price { get; init; }

    /// <summary>
    /// Gets the barcode (at most 50 characters).
    /// </summary>
    public Optional<string?> Barcode { get; init; }

    /// <summary>
    /// Gets the minimum stock (not negative).
    /// </summary>
    public Optional<decimal?> MinStock { get; init; }

    /// <summary>
    /// Gets a value indicating whether the variant is active (it is by default).
    /// </summary>
    public Optional<bool?> IsActive { get; init; }
}
