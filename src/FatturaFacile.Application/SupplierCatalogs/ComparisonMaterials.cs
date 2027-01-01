// <copyright file="ComparisonMaterials.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Collects the materials of a comparison from the lines typed in, a quote, a bill of materials and a purchase requisition.</summary>
/// <param name="data">The tables.</param>
public sealed class ComparisonMaterials(ComparisonRepositories data)
{
    /// <summary>Runs the collect async operation.</summary>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the collect async operation.</returns>
    public Task<IReadOnlyList<ComparisonMaterial>> CollectAsync(EvaluateComparisonInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return CollectCoreAsync(input, cancellationToken);
    }

    private static string Key(int position) => "L" + (position + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);

    private static ComparisonMaterial FromProduct(int position, CatalogProduct? product, decimal quantity, string? description, string source) =>
        new(Key(position), Math.Max(0.0001m, quantity), MaxLeadTimeDays: null, description, ItemId: null, product?.Barcode, product?.Sku, ManufacturerName: null, source);

    private async Task<CatalogProduct?> ProductAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value ? await data.Products.GetByIdAsync(value, cancellationToken).ConfigureAwait(false) : null;

    private async Task<IReadOnlyList<ComparisonMaterial>> CollectCoreAsync(EvaluateComparisonInput input, CancellationToken cancellationToken)
    {
        var materials = new List<ComparisonMaterial>();
        foreach (var line in input.Lines ?? [])
        {
            materials.Add(new ComparisonMaterial(
                string.IsNullOrEmpty(line.Key) ? Key(materials.Count) : line.Key,
                line.Quantity ?? 1m,
                line.MaxLeadTimeDays,
                line.Description,
                line.ItemId,
                line.EanGtin,
                line.ManufacturerCode,
                line.ManufacturerName,
                "manual"));
        }

        if (input.QuoteId is { } quoteId)
        {
            _ = await data.Quotes.GetByIdAsync(quoteId, cancellationToken).ConfigureAwait(false) ?? throw CatalogErrors.Missing("source");
            foreach (var line in (await data.QuoteItems.ListAsync(l => l.QuoteId == quoteId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.Position))
            {
                var product = await ProductAsync(line.ProductId, cancellationToken).ConfigureAwait(false);
                materials.Add(FromProduct(materials.Count, product, line.Quantity, line.Description, "quote"));
            }
        }

        if (input.BomId is { } bomId)
        {
            _ = await data.Boms.GetByIdAsync(bomId, cancellationToken).ConfigureAwait(false) ?? throw CatalogErrors.Missing("source");
            foreach (var line in (await data.BomLines.ListAsync(l => l.BomId == bomId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.Sequence))
            {
                var component = await data.ManufacturingItems.GetByIdAsync(line.ComponentItemId, cancellationToken).ConfigureAwait(false);
                var product = await ProductAsync(component?.ProductId, cancellationToken).ConfigureAwait(false);
                var quantity = line.QuantityPer * (1m + (line.ScrapPercentage / 100m)) * (input.Quantity ?? 1m);
                materials.Add(FromProduct(materials.Count, product, Math.Round(quantity, 4, MidpointRounding.AwayFromZero), product?.Name ?? component?.Name, "bom"));
            }
        }

        if (input.PurchaseRequestId is { } requisitionId)
        {
            _ = await data.Requisitions.GetByIdAsync(requisitionId, cancellationToken).ConfigureAwait(false) ?? throw CatalogErrors.Missing("source");
            foreach (var line in (await data.RequisitionLines.ListAsync(l => l.PurchaseRequisitionId == requisitionId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber))
            {
                var entry = line.SupplierCatalogId is { } catalogId ? await data.SupplierCatalogs.GetByIdAsync(catalogId, cancellationToken).ConfigureAwait(false) : null;
                var sku = entry?.InternalSku;
                var product = sku is null ? null : (await data.Products.ListAsync(p => p.Sku == sku, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
                materials.Add(FromProduct(materials.Count, product, line.Quantity, line.Description, "purchase_request"));
            }
        }

        return materials.Count > 0 ? materials : throw CatalogErrors.Invalid("no_material_lines", "lines", "There is no material to compare.");
    }
}
