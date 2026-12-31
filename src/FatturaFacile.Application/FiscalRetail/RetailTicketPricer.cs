// <copyright file="RetailTicketPricer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Prices the lines of a ticket like the till does and adds one discount line per promotion and VAT rate.</summary>
/// <param name="products">The products.</param>
/// <param name="prices">The price book of the till.</param>
/// <param name="promotions">The promotions.</param>
public sealed class RetailTicketPricer(IRepository<CatalogProduct> products, PosPriceBook prices, RetailPromotionReader promotions)
{
    /// <summary>Prices a ticket.</summary>
    /// <param name="items">The lines asked for.</param>
    /// <param name="priceListId">The price list of the till.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The priced ticket.</returns>
    /// <exception cref="FieldRuleViolationException">A product is unknown.</exception>
    public Task<RetailTicketPreviewDto> QuoteAsync(IReadOnlyList<RetailTicketItemInput> items, Guid? priceListId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return QuoteCoreAsync(items, priceListId, cancellationToken);
    }

    private async Task<RetailTicketPreviewDto> QuoteCoreAsync(IReadOnlyList<RetailTicketItemInput> items, Guid? priceListId, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.ProductId).OfType<Guid>().Distinct().ToArray();
        var found = (await products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var price = await prices.LoadAsync(priceListId, ids, cancellationToken).ConfigureAwait(false);
        var lines = new List<RetailTicketItemDto>(items.Count);
        foreach (var item in items)
        {
            CatalogProduct? product = null;
            if (item.ProductId is { } id && !found.TryGetValue(id, out product))
            {
                var field = string.Create(CultureInfo.InvariantCulture, $"items[{lines.Count}].product_id");
                throw new FieldRuleViolationException("pos_reference_not_found", field, "The selected record does not exist.");
            }

            var quantity = item.Quantity!.Value;
            lines.Add(new RetailTicketItemDto(
                product?.Id,
                string.IsNullOrWhiteSpace(item.Description) ? product!.Name : item.Description,
                quantity,
                item.UnitPrice ?? price(product!, quantity),
                item.TaxRate ?? product!.TaxRate));
        }

        var running = await promotions.RunningAsync(cancellationToken).ConfigureAwait(false);
        var applied = RetailPromotionEngine.Evaluate([.. lines.Select(l => new PromotionCartLine(l.ProductId, l.Quantity, l.UnitPrice, l.TaxRate))], running);
        // The discount comes off each line, rounded as the sale will be: the preview is what the till charges.
        var amounts = lines.Select((l, index) =>
        {
            var net = PosTotals.Money(l.Quantity * l.UnitPrice) - applied.Sum(a => a.LineShares.GetValueOrDefault(index));
            var vat = PosTotals.Money(net * l.TaxRate / 100m);
            return new PosLineAmounts(net, vat, net + vat);
        }).ToList();
        lines.AddRange(applied.SelectMany(a => a.ByRate.Select(r => new RetailTicketItemDto(ProductId: null, a.Name, 1m, -r.DiscountNet, r.TaxRate))));
        return new RetailTicketPreviewDto(
            lines,
            applied,
            applied.Sum(a => a.DiscountNet),
            amounts.Sum(a => a.Net),
            amounts.Sum(a => a.Vat),
            amounts.Sum(a => a.Gross));
    }
}
