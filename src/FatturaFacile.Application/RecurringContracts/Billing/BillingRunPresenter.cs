// <copyright file="BillingRunPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Builds the billing run views: the items of all the runs, their contracts, customers and invoices are read at once.
/// </summary>
/// <param name="items">The run items.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="contacts">The customers.</param>
/// <param name="invoices">The invoices.</param>
public sealed class BillingRunPresenter(
    IRepository<BillingRunItem> items,
    IRepository<RecurringContract> contracts,
    IRepository<Contact> contacts,
    IRepository<Invoice> invoices)
{
    /// <summary>Builds the views of runs.</summary>
    /// <param name="runList">The runs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the runs.</returns>
    public Task<IReadOnlyList<BillingRunDto>> PresentManyAsync(IReadOnlyList<BillingRun> runList, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(runList);
        return PresentManyCoreAsync(runList, cancellationToken);
    }

    /// <summary>Builds the view of a run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<BillingRunDto> PresentAsync(BillingRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return PresentOneAsync(run, cancellationToken);
    }

    private static BillingRunDto Build(
        BillingRun run,
        IEnumerable<BillingRunItem> itemRows,
        IReadOnlyDictionary<Guid, RecurringContract> contractMap,
        IReadOnlyDictionary<Guid, string?> customerNames,
        IReadOnlyDictionary<Guid, Invoice> invoiceMap) =>
        new(
            run.Id,
            run.TenantId,
            run.RunType,
            run.TargetDate,
            run.Status,
            run.ContractsProcessed,
            run.InvoicesGenerated,
            ContractAmounts.Format4(run.TotalAmount),
            run.StartedAt,
            run.FinishedAt,
            [.. itemRows.OrderBy(i => i.CreatedAt).ThenBy(i => i.Id).Select(i => Build(i, contractMap, customerNames, invoiceMap))],
            run.CreatedAt);

    private static BillingRunItemDto Build(
        BillingRunItem item,
        IReadOnlyDictionary<Guid, RecurringContract> contractMap,
        IReadOnlyDictionary<Guid, string?> customerNames,
        IReadOnlyDictionary<Guid, Invoice> invoiceMap)
    {
        var contract = contractMap.GetValueOrDefault(item.RecurringContractId);
        var invoice = item.InvoiceId is { } invoiceId ? invoiceMap.GetValueOrDefault(invoiceId) : null;
        return new BillingRunItemDto(
            item.Id,
            item.RunId,
            item.RecurringContractId,
            contract?.ContractNumber,
            contract is null ? null : customerNames.GetValueOrDefault(contract.CustomerId),
            item.BillingPeriodStart,
            item.BillingPeriodEnd,
            item.IdempotencyKey,
            item.InvoiceId,
            invoice?.InvoiceNumber,
            invoice is null ? null : ContractAmounts.Format4(invoice.TotalGross),
            item.Status,
            item.ErrorMessage,
            item.CreatedAt);
    }

    private async Task<BillingRunDto> PresentOneAsync(BillingRun run, CancellationToken cancellationToken)
    {
        var views = await PresentManyCoreAsync([run], cancellationToken).ConfigureAwait(false);
        return views[0];
    }

    private async Task<IReadOnlyList<BillingRunDto>> PresentManyCoreAsync(IReadOnlyList<BillingRun> runList, CancellationToken cancellationToken)
    {
        if (runList.Count == 0)
        {
            return [];
        }

        var runIds = runList.Select(r => r.Id).ToList();
        var itemRows = (await items.ListAsync(i => runIds.Contains(i.RunId), cancellationToken).ConfigureAwait(false)).ToLookup(i => i.RunId);
        var contractIds = itemRows.SelectMany(g => g).Select(i => i.RecurringContractId).Distinct().ToList();
        var contractMap = (await contracts.ListAsync(c => contractIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var customerIds = contractMap.Values.Select(c => c.CustomerId).Distinct().ToList();
        var customerNames = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.CompanyName);
        var invoiceIds = itemRows.SelectMany(g => g).Where(i => i.InvoiceId is not null).Select(i => i.InvoiceId!.Value).Distinct().ToList();
        var invoiceMap = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        return [.. runList.Select(run => Build(run, itemRows[run.Id], contractMap, customerNames, invoiceMap))];
    }
}
