// <copyright file="GetProductBarcodeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// Handles <see cref="GetProductBarcodeQuery"/>. A value the symbology cannot encode is a 422 on the "barcode" field with the
/// translated reason.
/// </summary>
/// <param name="products">The product repository.</param>
/// <param name="barcodes">The barcode service.</param>
/// <param name="translator">The translator.</param>
public sealed class GetProductBarcodeQueryHandler(IRepository<CatalogProduct> products, BarcodeService barcodes, ITranslator translator)
    : IRequestHandler<GetProductBarcodeQuery, BarcodeImage>
{
    /// <summary>
    /// The code of the rule violation raised when the barcode cannot be generated.
    /// </summary>
    public const string FailureCode = "barcode_generation_failed";

    /// <summary>
    /// The field the failure is reported on.
    /// </summary>
    public const string FailureField = "barcode";

    /// <inheritdoc/>
    public Task<BarcodeImage> Handle(GetProductBarcodeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BarcodeImage> HandleCoreAsync(GetProductBarcodeQuery query, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(query.ProductId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CatalogProduct), query.ProductId);
        var type = string.IsNullOrEmpty(query.Type) ? BarcodeType.Code128 : BarcodeTypes.Parse(query.Type);
        var format = string.IsNullOrEmpty(query.Format) ? BarcodeFormats.Svg : query.Format;
        var scale = string.IsNullOrEmpty(query.Scale) ? BarcodeService.DefaultScale : int.Parse(query.Scale, CultureInfo.InvariantCulture);
        var height = string.IsNullOrEmpty(query.Height) ? BarcodeService.DefaultHeight : int.Parse(query.Height, CultureInfo.InvariantCulture);
        var value = string.IsNullOrEmpty(product.Barcode) ? product.Sku : product.Barcode;

        try
        {
            return barcodes.Render(type, value, format, scale, height);
        }
        catch (BarcodeGenerationException failure)
        {
            var message = await translator.TranslateAsync(BarcodeFailure.TranslationPrefix + failure.Reason, locale: null, parameters: null, cancellationToken).ConfigureAwait(false)
                ?? failure.Message;
            throw new FieldRuleViolationException(FailureCode, FailureField, message);
        }
    }
}
