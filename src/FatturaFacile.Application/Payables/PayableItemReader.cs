// <copyright file="PayableItemReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Reads supplier open items together with their cash-discount figures (Laravel "OpenItemService": find and decorate).
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="runItems">The rows of the payment runs.</param>
/// <param name="runs">The payment runs.</param>
/// <param name="terms">The cash-discount terms.</param>
/// <param name="names">The supplier names.</param>
/// <param name="synchronizer">The synchronization with the received documents.</param>
public sealed class PayableItemReader(
    IRepository<PayableOpenItem> items,
    IRepository<PayablePaymentRunItem> runItems,
    IRepository<PayablePaymentRun> runs,
    SkontoTermsResolver terms,
    PayableSupplierNames names,
    PayableOpenItemSynchronizer synchronizer)
{
    /// <summary>
    /// Finds an item of the tenant, refreshes it from its received document and works out its discount.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="today">The reference day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked item with its figures.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The item does not exist for the tenant.</exception>
    public async Task<PayableItemRow> FindAsync(Guid id, DateOnly today, CancellationToken cancellationToken)
    {
        var item = await FindItemAsync(id, cancellationToken).ConfigureAwait(false);
        var rows = await DecorateAsync([item], today, cancellationToken).ConfigureAwait(false);
        return rows[0];
    }

    /// <summary>
    /// Finds a tracked item of the tenant and refreshes it from its received document.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked item.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The item does not exist for the tenant.</exception>
    public async Task<PayableOpenItem> FindItemAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PayableErrors.ItemNotFound();
        return await synchronizer.RefreshAsync(item, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Works out the discount of a set of items at a day and finds the run that reserves each.
    /// </summary>
    /// <param name="source">The items.</param>
    /// <param name="today">The reference day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows, in the order of the items.</returns>
    public Task<IReadOnlyList<PayableItemRow>> DecorateAsync(IReadOnlyList<PayableOpenItem> source, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        return DecorateCoreAsync(source, today, cancellationToken);
    }

    private async Task<Dictionary<Guid, Guid>> ReservingRunsAsync(List<Guid> itemIds, CancellationToken cancellationToken)
    {
        var rows = await runItems.ListAsync(r => itemIds.Contains(r.OpenItemId), cancellationToken).ConfigureAwait(false);
        var runIds = rows.Select(r => r.PaymentRunId).Distinct().ToList();
        var active = (await runs.ListAsync(r => runIds.Contains(r.Id), cancellationToken).ConfigureAwait(false))
            .Where(r => PaymentRunStatuses.IsActive(r.Status))
            .Select(r => r.Id)
            .ToHashSet();
        var result = new Dictionary<Guid, Guid>();
        foreach (var row in rows.Where(r => active.Contains(r.PaymentRunId)))
        {
            result[row.OpenItemId] = row.PaymentRunId;
        }

        return result;
    }

    private async Task<IReadOnlyList<PayableItemRow>> DecorateCoreAsync(IReadOnlyList<PayableOpenItem> source, DateOnly today, CancellationToken cancellationToken)
    {
        if (source.Count == 0)
        {
            return [];
        }

        var termsByItem = await terms.ForItemsAsync(source, cancellationToken).ConfigureAwait(false);
        var suppliers = await names.LoadAsync([.. source.Select(i => i.SupplierId)], cancellationToken).ConfigureAwait(false);
        var reserving = await ReservingRunsAsync([.. source.Select(i => i.Id)], cancellationToken).ConfigureAwait(false);
        return
        [
            .. source.Select(item => new PayableItemRow(
                item,
                PayableSupplierNames.Of(suppliers.GetValueOrDefault(item.SupplierId)),
                SkontoCalculator.Calculate(termsByItem.GetValueOrDefault(item.Id), item.DocumentDate, item.OpenAmount, item.IsCreditNote, item.IsPartiallyPaid, today),
                reserving.GetValueOrDefault(item.Id))),
        ];
    }
}
