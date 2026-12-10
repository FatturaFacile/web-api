// <copyright file="UpdateProductVariantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Updates the supplied fields of a variant. Attributes sent replace the option attributes (size, colour, ...) of the variant
/// and rebuild its name.
/// </summary>
/// <param name="VariantId">The variant.</param>
public sealed record UpdateProductVariantCommand(Guid VariantId) : ICommand<ProductVariantDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the SKU (at most 50 characters, unique per tenant).
    /// </summary>
    public Optional<string?> Sku { get; init; }

    /// <summary>
    /// Gets the attributes: one to five option values and optionally the "discontinue_on_zero_stock" flag.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> Attributes { get; init; }

    /// <summary>
    /// Gets the top-level "discontinue_on_zero_stock" flag.
    /// </summary>
    public Optional<bool?> DiscontinueOnZeroStock { get; init; }

    /// <summary>
    /// Gets the sale price (not negative).
    /// </summary>
    public Optional<decimal?> Price { get; init; }

    /// <summary>
    /// Gets the barcode (at most 50 characters); <see langword="null"/> clears it.
    /// </summary>
    public Optional<string?> Barcode { get; init; }

    /// <summary>
    /// Gets the minimum stock (not negative); <see langword="null"/> clears it.
    /// </summary>
    public Optional<decimal?> MinStock { get; init; }

    /// <summary>
    /// Gets a value indicating whether the variant is active.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }
}
