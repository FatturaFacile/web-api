// <copyright file="LabelContentOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Barcodes;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// The resolved content options of a label.
/// </summary>
/// <param name="ShowName">Whether the product name is printed.</param>
/// <param name="ShowSku">Whether the SKU is printed.</param>
/// <param name="ShowPrice">Whether the price is printed.</param>
/// <param name="PriceIncludesTax">Whether the printed price includes tax.</param>
/// <param name="ShowBarcode">Whether the barcode is printed.</param>
/// <param name="BarcodeType">The barcode type.</param>
/// <param name="FontSizePt">The base font size in points.</param>
public sealed record LabelContentOptions(
    bool ShowName,
    bool ShowSku,
    bool ShowPrice,
    bool PriceIncludesTax,
    bool ShowBarcode,
    BarcodeType BarcodeType,
    decimal FontSizePt)
{
    /// <summary>
    /// Gets the factory defaults, used when neither the request nor the preset overrides an option.
    /// </summary>
    public static LabelContentOptionsInput Defaults { get; } = new(
        ShowName: true,
        ShowSku: true,
        ShowPrice: true,
        PriceIncludesTax: true,
        ShowBarcode: true,
        BarcodeType: "code128",
        FontSizePt: 8m);

    /// <summary>
    /// Merges option layers; a later layer wins over an earlier one.
    /// </summary>
    /// <param name="layers">The layers from the weakest to the strongest; <see langword="null"/> layers are skipped.</param>
    /// <returns>The resolved options.</returns>
    public static LabelContentOptions Resolve(params LabelContentOptionsInput?[] layers)
    {
        ArgumentNullException.ThrowIfNull(layers);
        var merged = Defaults;
        foreach (var layer in layers.OfType<LabelContentOptionsInput>())
        {
            merged = new LabelContentOptionsInput(
                layer.ShowName ?? merged.ShowName,
                layer.ShowSku ?? merged.ShowSku,
                layer.ShowPrice ?? merged.ShowPrice,
                layer.PriceIncludesTax ?? merged.PriceIncludesTax,
                layer.ShowBarcode ?? merged.ShowBarcode,
                layer.BarcodeType ?? merged.BarcodeType,
                layer.FontSizePt ?? merged.FontSizePt);
        }

        return new LabelContentOptions(
            merged.ShowName ?? true,
            merged.ShowSku ?? true,
            merged.ShowPrice ?? true,
            merged.PriceIncludesTax ?? true,
            merged.ShowBarcode ?? true,
            BarcodeTypes.TryParse(merged.BarcodeType, out var type) ? type : BarcodeType.Code128,
            merged.FontSizePt ?? 8m);
    }
}
