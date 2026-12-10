// <copyright file="GenerateProductVariantsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Generates the variants of a parent product from an attribute matrix: every missing combination of the attribute values
/// becomes a variant, combinations that already exist are skipped.
/// </summary>
/// <param name="ParentId">The parent product.</param>
public sealed record GenerateProductVariantsCommand(Guid ParentId) : ICommand<GeneratedVariantsDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the matrix: one to five attribute names, each with a list of values (at most 250 combinations in total).
    /// </summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> Attributes { get; init; }

    /// <summary>
    /// Gets the change applied to the price of the parent.
    /// </summary>
    public Optional<PriceModifier?> PriceModifier { get; init; }

    /// <summary>
    /// Gets a value indicating whether the SKUs are derived from the attribute values (the default) instead of numbered.
    /// </summary>
    public Optional<bool?> AutoGenerateSku { get; init; }

    /// <summary>
    /// Gets a value indicating whether a barcode is generated for every variant.
    /// </summary>
    public Optional<bool?> GenerateBarcode { get; init; }

    /// <summary>
    /// Gets the type of the generated barcodes: "ean13" (the default) or "code128".
    /// </summary>
    public Optional<string?> BarcodeType { get; init; }

    /// <summary>
    /// Gets a value indicating whether the variants are switched off when their stock reaches zero.
    /// </summary>
    public Optional<bool?> DiscontinueOnZeroStock { get; init; }

    /// <summary>
    /// Gets the minimum stock of the variants (not negative); the minimum of the parent when absent.
    /// </summary>
    public Optional<decimal?> MinStock { get; init; }
}
