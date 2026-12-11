// <copyright file="SettlementSupply.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The supply a final settlement invoice bills (Laravel "FinalSettlementService::supplyLines"): the open lines of the order, the lines of
/// the quote or the lines of the contract.
/// </summary>
/// <param name="orderLines">The lines of the orders.</param>
/// <param name="quoteItems">The lines of the quotes.</param>
/// <param name="billing">The billing progress of the orders.</param>
public sealed class SettlementSupply(SalesOrderLineStore orderLines, IRepository<QuoteItem> quoteItems, InvoiceBilling billing)
{
    /// <summary>Gets the lines the final invoice bills.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">There is nothing left to bill.</exception>
    public Task<IReadOnlyList<InvoiceLineDraft>> LinesAsync(DownPaymentChain chain, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        return LinesCoreAsync(chain, cancellationToken);
    }

    /// <summary>Adds the billed quantities to their order lines.</summary>
    /// <param name="billed">The lines the final invoice billed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the order lines are updated.</returns>
    public Task RecordBilledAsync(IReadOnlyList<InvoiceLineDraft> billed, CancellationToken cancellationToken) =>
        billing.RecordBilledAsync(billed, cancellationToken);

    private async Task<IReadOnlyList<InvoiceLineDraft>> LinesCoreAsync(DownPaymentChain chain, CancellationToken cancellationToken)
    {
        IReadOnlyList<InvoiceLineDraft> lines;
        if (chain.SalesOrderId is { } orderId)
        {
            lines = InvoiceBilling.OpenOrderLines(await orderLines.ListAsync(orderId, cancellationToken).ConfigureAwait(false));
        }
        else if (string.Equals(chain.SourceType, SourceTypes.Quote, StringComparison.Ordinal))
        {
            var items = await quoteItems.ListAsync(i => i.QuoteId == chain.SourceId && i.IsSelected, cancellationToken).ConfigureAwait(false);
            lines =
            [
                .. items.OrderBy(i => i.Position).ThenBy(i => i.Id).Select(i => new InvoiceLineDraft(i.Description, i.Quantity, i.UnitPrice, i.TaxRate, i.DiscountPercentage) { ProductId = i.ProductId, Uom = i.Uom }),
            ];
        }
        else
        {
            lines = [.. DownPaymentJson.ReadSupply(chain).Select(l => new InvoiceLineDraft(l.Description.Length > 0 ? l.Description : "Supply", 1m, l.Net, l.VatRate))];
        }

        return lines.Count == 0 ? throw DownPaymentErrors.NothingLeftToSettle() : lines;
    }
}
