// <copyright file="RenderBarcodeLabelQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Handles <see cref="RenderBarcodeLabelQuery"/> (the legacy "StockLabelService::render"). An item prints its EAN-13 when asked for
/// one, otherwise its own code or SKU; lots, serial numbers and bins print their identifier. A value the symbology cannot encode is a
/// 422 on the "barcode" field. Packages are not migrated yet, so a package is never found.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="lots">The lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="bins">The bins.</param>
/// <param name="barcodes">The barcode service.</param>
/// <param name="translator">The translator.</param>
public sealed class RenderBarcodeLabelQueryHandler(
    IRepository<StockItem> items,
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    IRepository<WarehouseBin> bins,
    BarcodeService barcodes,
    ITranslator translator)
    : IRequestHandler<RenderBarcodeLabelQuery, BarcodeLabelDto>
{
    /// <summary>
    /// The code of the rule violation raised when the barcode cannot be generated.
    /// </summary>
    public const string FailureCode = "barcode_generation_failed";

    /// <summary>
    /// The kinds of record a label can be printed for.
    /// </summary>
    public static readonly IReadOnlyList<string> Targets = ["item", "lot", "serial", "bin", "package"];

    /// <summary>
    /// The symbologies a label can use.
    /// </summary>
    public static readonly IReadOnlyList<string> Symbologies = ["ean13", "code39"];

    /// <summary>
    /// The image formats of a label.
    /// </summary>
    public static readonly IReadOnlyList<string> Formats = [BarcodeFormats.Svg, BarcodeFormats.Png];

    /// <inheritdoc/>
    public Task<BarcodeLabelDto> Handle(RenderBarcodeLabelQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<string?> ValueOfAsync(string target, Guid id, BarcodeType symbology, CancellationToken cancellationToken)
    {
        switch (target)
        {
            case "item":
                var item = await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), id);
                return symbology == BarcodeType.Ean13 ? item.BarcodeEan13 : item.BarcodeCustom ?? item.Sku;
            case "lot":
                return (await lots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockLot), id)).LotNumber;
            case "serial":
                return (await serials.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), id)).SerialNumber;
            case "bin":
                return (await bins.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), id)).Barcode;
            default:
                throw EntityNotFoundException.For("StockPackage", id);
        }
    }

    private async Task<BarcodeLabelDto> HandleCoreAsync(RenderBarcodeLabelQuery query, CancellationToken cancellationToken)
    {
        var target = query.Target.Value!;
        var id = query.Id.Value!.Value;
        var type = BarcodeTypes.Parse(query.Symbology.Value);
        var format = string.IsNullOrEmpty(query.Format.Value) ? BarcodeFormats.Svg : query.Format.Value;
        var value = await ValueOfAsync(target, id, type, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrEmpty(value))
        {
            throw InventoryErrors.NoCode(target);
        }

        try
        {
            var image = barcodes.Render(type, value, format);
            var png = string.Equals(format, BarcodeFormats.Png, StringComparison.OrdinalIgnoreCase);
            var content = png
                ? Convert.ToBase64String(image.Content.Span)
                : System.Text.Encoding.UTF8.GetString(image.Content.Span);
            return new BarcodeLabelDto(target, id, BarcodeTypes.NameOf(type), image.Value, png ? BarcodeFormats.Png : BarcodeFormats.Svg, content);
        }
        catch (BarcodeGenerationException failure)
        {
            var message = await translator.TranslateAsync(BarcodeFailure.TranslationPrefix + failure.Reason, locale: null, parameters: null, cancellationToken).ConfigureAwait(false)
                ?? failure.Message;
            throw new FieldRuleViolationException(FailureCode, "barcode", message);
        }
    }
}
