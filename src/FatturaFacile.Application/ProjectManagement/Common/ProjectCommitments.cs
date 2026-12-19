// <copyright file="ProjectCommitments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Common;

/// <summary>
/// Reads the open purchase commitments of a project, with the rule of the cost ledger: the value of the quantity still to be
/// received on the lines of the open purchase orders (approved, sent, confirmed or partially received) that name the project,
/// converted into the company currency at the rate of the order date.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="items">The purchase order lines.</param>
/// <param name="rates">The currency conversion.</param>
public sealed class ProjectCommitments(IRepository<PurchaseOrder> orders, IRepository<PurchaseOrderItem> items, LedgerRates rates)
{
    /// <summary>Sums the open commitments of a project.</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open commitments in the company currency, rounded to cents.</returns>
    public Task<decimal> OpenAsync(PrjProject project, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return OpenCoreAsync(project, cancellationToken);
    }

    private async Task<decimal> OpenCoreAsync(PrjProject project, CancellationToken cancellationToken)
    {
        var open = PrjLedgerVocabulary.OpenOrderStatuses;
        var found = await orders.ListAsync(o => o.ProjectId == project.Id && open.Contains(o.Status), cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return 0m;
        }

        var currency = project.Currency.ToUpperInvariant();
        var baseCurrency = await rates.BaseCurrencyAsync(currency, cancellationToken).ConfigureAwait(false);
        var total = 0m;
        foreach (var order in found)
        {
            var lines = await items.ListAsync(i => i.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
            var value = lines.Sum(i => Math.Max(i.Quantity - i.QuantityReceived, 0m) * i.UnitPrice);
            var orderCurrency = string.IsNullOrWhiteSpace(order.Currency) ? currency : order.Currency.ToUpperInvariant();
            total += value * await rates.RateAsync(orderCurrency, baseCurrency, order.Date, cancellationToken).ConfigureAwait(false);
        }

        return Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }
}
