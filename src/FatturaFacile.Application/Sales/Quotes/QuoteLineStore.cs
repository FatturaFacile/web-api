// <copyright file="QuoteLineStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Reads and writes the lines of a quote and computes the document totals from them. An optional line the customer did
/// not select stays on the quote but is not part of its totals.
/// </summary>
/// <param name="items">The line repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class QuoteLineStore(IRepository<QuoteItem> items, ITenantProvider tenants)
{
    /// <summary>
    /// Converts a stored line back to a request line (used to copy the lines of a revised quote).
    /// </summary>
    /// <param name="item">The stored line.</param>
    /// <returns>The request line.</returns>
    public static QuoteLineInput ToInput(QuoteItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new QuoteLineInput(
            item.ProductId,
            item.Description,
            item.Quantity,
            item.UnitPrice,
            item.TaxRate,
            item.DiscountPercentage,
            item.CostPrice,
            item.LaborCost,
            ConfigurationSnapshots.Parse(item.ConfigurationSnapshot),
            item.IsOptional,
            item.IsSelected);
    }

    /// <summary>
    /// Lists the lines of a quote in the order they were written.
    /// </summary>
    /// <param name="quoteId">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<QuoteItem>> ListAsync(Guid quoteId, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.QuoteId == quoteId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(i => i.Position).ThenBy(i => i.Id)];
    }

    /// <summary>
    /// Writes the lines of a quote (replacing the stored ones when asked) and stores the computed totals on the quote.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="inputs">The validated request lines.</param>
    /// <param name="replace">Whether the stored lines are removed first.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals stored on the quote.</returns>
    public Task<DocumentTotals> WriteAsync(Quote quote, IReadOnlyList<QuoteLineInput> inputs, bool replace, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(inputs);
        return WriteCoreAsync(quote, inputs, replace, cancellationToken);
    }

    private static PricedLine ToPricedLine(QuoteLineInput input) =>
        new(input.Quantity!.Value, input.UnitPrice!.Value, input.TaxRate!.Value, input.DiscountPercentage ?? 0m);

    private static bool IsBillable(QuoteLineInput input) => !(input.IsOptional ?? false) || (input.IsSelected ?? true);

    private static QuoteItem Build(Guid quoteId, Guid? tenant, QuoteLineInput input, decimal lineNet)
    {
        var item = new QuoteItem(quoteId, input.Description!, input.Quantity!.Value, input.UnitPrice!.Value, input.TaxRate!.Value);
        item.AssignTenant(tenant);
        item.SetProduct(input.ProductId);
        item.SetAmounts(input.DiscountPercentage ?? 0m, lineNet);
        item.SetCosts(input.CostPrice ?? 0m, input.LaborCost ?? 0m);
        item.SetConfigurationSnapshot(ConfigurationSnapshots.Serialize(input.ConfigurationSnapshot));
        item.SetOptional(input.IsOptional ?? false, input.IsSelected ?? true);
        return item;
    }

    private async Task<DocumentTotals> WriteCoreAsync(Quote quote, IReadOnlyList<QuoteLineInput> inputs, bool replace, CancellationToken cancellationToken)
    {
        if (replace)
        {
            foreach (var stale in await items.ListAsync(i => i.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false))
            {
                items.Remove(stale);
            }
        }

        var priced = inputs.Select(ToPricedLine).ToList();
        var lineNets = DocumentTotalsCalculator.LineNets(priced);
        var totals = DocumentTotalsCalculator.Calculate([.. priced.Where((_, index) => IsBillable(inputs[index]))]);
        var tenant = quote.TenantId ?? tenants.TenantId;
        for (var index = 0; index < inputs.Count; index++)
        {
            var item = Build(quote.Id, tenant, inputs[index], lineNets[index]);
            item.SetPosition(index);
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        }

        quote.SetTotals(totals.Subtotal, totals.DiscountTotal, totals.TotalNet, totals.TotalTax, totals.TotalGross);
        return totals;
    }
}
