// <copyright file="ProductVariantPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// The fields of a product variant request body (creation or update), read with partial-update semantics.
/// </summary>
public sealed class ProductVariantPayload
{
    private readonly JsonFieldReader _reader;

    private ProductVariantPayload(JsonFieldReader reader)
    {
        _reader = reader;
    }

    /// <summary>
    /// Gets the SKU.
    /// </summary>
    public Optional<string?> Sku { get; private init; }

    /// <summary>
    /// Gets the attributes.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> Attributes { get; private init; }

    /// <summary>
    /// Gets the top-level "discontinue_on_zero_stock" flag.
    /// </summary>
    public Optional<bool?> DiscontinueOnZeroStock { get; private init; }

    /// <summary>
    /// Gets the sale price.
    /// </summary>
    public Optional<decimal?> Price { get; private init; }

    /// <summary>
    /// Gets the barcode.
    /// </summary>
    public Optional<string?> Barcode { get; private init; }

    /// <summary>
    /// Gets the minimum stock.
    /// </summary>
    public Optional<decimal?> MinStock { get; private init; }

    /// <summary>
    /// Gets the active flag.
    /// </summary>
    public Optional<bool?> IsActive { get; private init; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync{T}"/>.</returns>
    public static ProductVariantPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new ProductVariantPayload(reader)
        {
            Sku = reader.ReadString(body, "sku"),
            Attributes = reader.ReadObject(body, "attributes"),
            DiscontinueOnZeroStock = reader.ReadBoolean(body, VariantAttributes.DiscontinueFlag),
            Price = reader.ReadDecimal(body, "price"),
            Barcode = reader.ReadString(body, "barcode"),
            MinStock = reader.ReadDecimal(body, "min_stock"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<T> EnsureTypesAsync<T>(T command, IValidator<T> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the creation command.
    /// </summary>
    /// <param name="parentId">The parent product.</param>
    /// <returns>The command.</returns>
    public CreateProductVariantCommand ToCreateCommand(Guid parentId) => new(parentId)
    {
        Sku = Sku,
        Attributes = Attributes,
        DiscontinueOnZeroStock = DiscontinueOnZeroStock,
        Price = Price,
        Barcode = Barcode,
        MinStock = MinStock,
        IsActive = IsActive,
    };

    /// <summary>
    /// Builds the update command.
    /// </summary>
    /// <param name="variantId">The variant.</param>
    /// <returns>The command.</returns>
    public UpdateProductVariantCommand ToUpdateCommand(Guid variantId) => new(variantId)
    {
        Sku = Sku,
        Attributes = Attributes,
        DiscontinueOnZeroStock = DiscontinueOnZeroStock,
        Price = Price,
        Barcode = Barcode,
        MinStock = MinStock,
        IsActive = IsActive,
    };
}
