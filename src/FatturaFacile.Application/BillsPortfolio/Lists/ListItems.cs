// <copyright file="ListItems.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The items of the lists: finding, releasing and closing the list when nothing is left open.</summary>
/// <param name="lists">The lists.</param>
/// <param name="items">The items.</param>
/// <param name="clock">The clock.</param>
public sealed class ListItems(IRepository<BillDiscountList> lists, IRepository<BillDiscountListItem> items, IDateTimeProvider clock)
{
    /// <summary>Gets the items of a list, in the order they were added.</summary>
    /// <param name="listId">The list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items.</returns>
    public async Task<IReadOnlyList<BillDiscountListItem>> OfAsync(Guid listId, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.BillDiscountListId == listId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(i => i.Id)];
    }

    /// <summary>Gets the open item of an effect.</summary>
    /// <param name="effectId">The effect.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item, or null when the effect is in no list.</returns>
    public async Task<BillDiscountListItem?> OpenOfAsync(Guid effectId, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.PortfolioEffectId == effectId && i.Status == ListItemStatuses.Open, cancellationToken).ConfigureAwait(false);
        return rows.OrderByDescending(i => i.Id).FirstOrDefault();
    }

    /// <summary>Gets the bank account of the list of an item.</summary>
    /// <param name="item">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bank account.</returns>
    public Task<Guid?> BankAccountOfAsync(BillDiscountListItem item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return BankAccountOfCoreAsync(item, cancellationToken);
    }

    /// <summary>Releases the item of a returned effect and closes its list when it was the last one open.</summary>
    /// <param name="item">The item.</param>
    /// <param name="date">The date of the return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReturnAsync(BillDiscountListItem item, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return ReturnCoreAsync(item, date, cancellationToken);
    }

    /// <summary>Releases an item.</summary>
    /// <param name="item">The item.</param>
    /// <param name="status">Settled or returned.</param>
    public void Release(BillDiscountListItem item, string status)
    {
        ArgumentNullException.ThrowIfNull(item);
        item.Release(status, clock.UtcNow);
        items.Update(item);
    }

    /// <summary>Closes the list when every item still open in the store is being released now.</summary>
    /// <param name="list">The list.</param>
    /// <param name="released">The items released by the current operation.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CloseIfDoneAsync(BillDiscountList list, IReadOnlyCollection<Guid> released, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(list);
        ArgumentNullException.ThrowIfNull(released);
        return CloseIfDoneCoreAsync(list, released, date, cancellationToken);
    }

    private async Task<Guid?> BankAccountOfCoreAsync(BillDiscountListItem item, CancellationToken cancellationToken) =>
        (await lists.GetByIdAsync(item.BillDiscountListId, cancellationToken).ConfigureAwait(false))?.BankAccountId;

    private async Task ReturnCoreAsync(BillDiscountListItem item, DateOnly date, CancellationToken cancellationToken)
    {
        Release(item, ListItemStatuses.Returned);
        if (await lists.GetByIdAsync(item.BillDiscountListId, cancellationToken).ConfigureAwait(false) is { } list)
        {
            await CloseIfDoneAsync(list, [item.Id], date, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task CloseIfDoneCoreAsync(BillDiscountList list, IReadOnlyCollection<Guid> released, DateOnly date, CancellationToken cancellationToken)
    {
        var listId = list.Id;
        var open = await items.ListAsync(i => i.BillDiscountListId == listId && i.Status == ListItemStatuses.Open, cancellationToken).ConfigureAwait(false);
        if (open.All(i => released.Contains(i.Id)))
        {
            list.Close(date);
        }

        lists.Update(list);
    }
}
