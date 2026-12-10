// <copyright file="VariantBuildOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Barcodes;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// How a variant is built from its parent.
/// </summary>
public sealed record VariantBuildOptions
{
    /// <summary>
    /// Gets the change applied to the price of the parent.
    /// </summary>
    public PriceModifier? PriceModifier { get; init; }

    /// <summary>
    /// Gets a value indicating whether the SKU is derived from the parent SKU and the attribute values (otherwise it is the
    /// parent SKU with a sequence number).
    /// </summary>
    public bool AutoGenerateSku { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether a barcode is generated when none is given.
    /// </summary>
    public bool GenerateBarcode { get; init; }

    /// <summary>
    /// Gets the type of the generated barcode (EAN-13 or Code 128).
    /// </summary>
    public BarcodeType BarcodeType { get; init; } = BarcodeType.Ean13;

    /// <summary>
    /// Gets a value indicating whether the variant is switched off when its stock reaches zero.
    /// </summary>
    public bool DiscontinueOnZeroStock { get; init; }

    /// <summary>
    /// Gets the minimum stock of the variant; the minimum of the parent when <see langword="null"/>.
    /// </summary>
    public decimal? MinStock { get; init; }

    /// <summary>
    /// Gets the sequence number of the variant when the SKU is sequential.
    /// </summary>
    public int Sequence { get; init; }
}
