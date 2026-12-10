// <copyright file="PrintLabelsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Handles <see cref="PrintLabelsCommand"/>: resolves the (tenant scoped) products, prices them, encodes their barcode, lays the
/// labels out on the sheet - skipping the start offset on partly used sheets - and renders the PDF. A product that cannot be
/// encoded with the chosen barcode type is a 422 that names every such line.
/// </summary>
/// <param name="products">The product repository.</param>
/// <param name="brands">The brand repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="resolver">The layout resolver.</param>
/// <param name="barcodes">The barcode service.</param>
/// <param name="translator">The translator.</param>
/// <param name="clock">The clock.</param>
public sealed class PrintLabelsCommandHandler(
    IRepository<CatalogProduct> products,
    IRepository<ProductBrand> brands,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    LabelLayoutResolver resolver,
    BarcodeService barcodes,
    ITranslator translator,
    IDateTimeProvider clock)
    : IRequestHandler<PrintLabelsCommand, LabelPdfFile>
{
    private const string DefaultCurrency = "EUR";

    /// <inheritdoc/>
    public Task<LabelPdfFile> Handle(PrintLabelsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LabelPdfFile> HandleCoreAsync(PrintLabelsCommand command, CancellationToken cancellationToken)
    {
        var resolution = await resolver.ResolveAsync(command, cancellationToken).ConfigureAwait(false);
        var config = resolution.Config ?? throw new RequestValidationException(resolution.Failures.GroupBy(f => f.Key, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)[.. g.Select(f => f.Value)], StringComparer.Ordinal));
        var options = LabelContentOptions.Resolve(resolution.PresetDefaults, command.ContentOptions.Value);
        var items = command.Items.Value ?? [];

        var ids = items.Where(i => i.ProductId is not null).Select(i => i.ProductId!.Value).Distinct().ToArray();
        var found = (await products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var brandIds = found.Values.Where(p => p.BrandId is not null).Select(p => p.BrandId!.Value).Distinct().ToArray();
        var brandNames = brandIds.Length == 0
            ? []
            : (await brands.ListAsync(b => brandIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id, b => b.Name);
        var currency = await CurrencyAsync(cancellationToken).ConfigureAwait(false);

        var labels = new Dictionary<Guid, LabelCell>();
        var failures = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var failed = new HashSet<Guid>();
        for (var index = 0; index < items.Count; index++)
        {
            if (items[index].ProductId is not { } id || !found.TryGetValue(id, out var product) || labels.ContainsKey(id) || failed.Contains(id))
            {
                continue;
            }

            try
            {
                labels[id] = await BuildCellAsync(product, options, currency, product.BrandId is { } brand ? brandNames.GetValueOrDefault(brand) : null, cancellationToken).ConfigureAwait(false);
            }
            catch (BarcodeGenerationException failure)
            {
                _ = failed.Add(id);
                failures[string.Create(CultureInfo.InvariantCulture, $"items.{index}.product_id")] = [await NotEncodableAsync(product.Sku, failure, cancellationToken).ConfigureAwait(false)];
            }
        }

        if (failures.Count > 0)
        {
            throw new RequestValidationException(failures);
        }

        // Empty cells first, so a partly used sheet continues where the previous print stopped.
        var cells = new List<LabelCell?>(config.StartOffset);
        cells.AddRange(Enumerable.Repeat<LabelCell?>(element: null, config.StartOffset));
        foreach (var item in items)
        {
            if (item.ProductId is { } id && labels.TryGetValue(id, out var cell))
            {
                cells.AddRange(Enumerable.Repeat<LabelCell?>(cell, item.Quantity ?? 0));
            }
        }

        var pages = cells.Chunk(config.LabelsPerPage).Cast<IReadOnlyList<LabelCell?>>().ToList();
        var pdf = LabelSheetPdfWriter.Write(config, options, pages);
        var name = "Labels-" + clock.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".pdf";
        return new LabelPdfFile(pdf, name, command.Inline);
    }

    private async Task<LabelCell> BuildCellAsync(CatalogProduct product, LabelContentOptions options, string currency, string? brand, CancellationToken cancellationToken)
    {
        string? price = null;
        string? note = null;
        if (options.ShowPrice)
        {
            var amount = options.PriceIncludesTax
                ? Math.Round(product.SalePrice * (1 + (product.TaxRate / 100m)), 2, MidpointRounding.AwayFromZero)
                : Math.Round(product.SalePrice, 2, MidpointRounding.AwayFromZero);
            price = amount.ToString("0.00", CultureInfo.InvariantCulture) + " " + currency;
            note = options.PriceIncludesTax
                ? await TranslateAsync("labels.price.including_tax", "incl. VAT", cancellationToken).ConfigureAwait(false)
                : await TranslateAsync("labels.price.excluding_tax", "excl. VAT", cancellationToken).ConfigureAwait(false);
        }

        BarcodeSymbol? symbol = null;
        if (options.ShowBarcode)
        {
            symbol = barcodes.Encode(options.BarcodeType, string.IsNullOrEmpty(product.Barcode) ? product.Sku : product.Barcode);
        }

        return new LabelCell(product.Name, product.Sku, brand, price, note, symbol);
    }

    private async Task<string> NotEncodableAsync(string sku, BarcodeGenerationException failure, CancellationToken cancellationToken)
    {
        var reason = await TranslateAsync(BarcodeFailure.TranslationPrefix + failure.Reason, failure.Message, cancellationToken).ConfigureAwait(false);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["sku"] = sku, ["reason"] = reason };
        return await translator.TranslateAsync("labels.errors.product_not_encodable", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? $"Product \"{sku}\" cannot be encoded: {reason}";
    }

    private async Task<string> TranslateAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<string> CurrencyAsync(CancellationToken cancellationToken)
    {
        if (tenantProvider.TenantId is not { } id)
        {
            return DefaultCurrency;
        }

        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return string.IsNullOrEmpty(tenant?.DefaultCurrency) ? DefaultCurrency : tenant.DefaultCurrency;
    }
}
