// <copyright file="PriceHistoryRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Pricing.History;

/// <summary>
/// Writes the immutable price history rows (Laravel "PriceHistoryRecorder" and "PriceChangeObserver"). The handlers that
/// create, change or delete a price list item or a special price call it; the rows are saved with the unit of work.
/// </summary>
/// <param name="histories">The history rows.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class PriceHistoryRecorder(
    IRepository<PriceListHistory> histories,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>Records the creation of a price list item.</summary>
    /// <param name="item">The new item.</param>
    /// <param name="reason">The reason of the change, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the row is tracked.</returns>
    public Task ItemCreatedAsync(PriceListItem item, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return WriteItemAsync(item, before: null, PriceSnapshot.Of(item), reason, cancellationToken);
    }

    /// <summary>Records the change of a price list item; nothing is written when its price and discount are the same.</summary>
    /// <param name="item">The changed item.</param>
    /// <param name="before">The price and discount before the change.</param>
    /// <param name="reason">The reason of the change, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the row, if any, is tracked.</returns>
    public Task ItemUpdatedAsync(PriceListItem item, PriceSnapshot before, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(before);
        var after = PriceSnapshot.Of(item);
        return before == after ? Task.CompletedTask : WriteItemAsync(item, before, after, reason, cancellationToken);
    }

    /// <summary>Records the deletion of a price list item.</summary>
    /// <param name="item">The deleted item.</param>
    /// <param name="reason">The reason, or <see langword="null"/> for "deleted".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the row is tracked.</returns>
    public Task ItemDeletedAsync(PriceListItem item, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return WriteItemAsync(item, PriceSnapshot.Of(item), after: null, reason ?? PriceListHistory.DeletedReason, cancellationToken);
    }

    /// <summary>Records the creation of a special price.</summary>
    /// <param name="special">The new special price.</param>
    /// <param name="reason">The reason of the change, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the row is tracked.</returns>
    public Task SpecialCreatedAsync(CustomerSpecialPrice special, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(special);
        return WriteSpecialAsync(special, before: null, PriceSnapshot.Of(special), reason, cancellationToken);
    }

    /// <summary>Records the change of a special price; nothing is written when its price and discount are the same.</summary>
    /// <param name="special">The changed special price.</param>
    /// <param name="before">The price and discount before the change.</param>
    /// <param name="reason">The reason of the change, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the row, if any, is tracked.</returns>
    public Task SpecialUpdatedAsync(CustomerSpecialPrice special, PriceSnapshot before, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(special);
        ArgumentNullException.ThrowIfNull(before);
        var after = PriceSnapshot.Of(special);
        return before == after ? Task.CompletedTask : WriteSpecialAsync(special, before, after, reason, cancellationToken);
    }

    /// <summary>Records the deletion of a special price.</summary>
    /// <param name="special">The deleted special price.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the row is tracked.</returns>
    public Task SpecialDeletedAsync(CustomerSpecialPrice special, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(special);
        return WriteSpecialAsync(special, PriceSnapshot.Of(special), after: null, PriceListHistory.DeletedReason, cancellationToken);
    }

    private Task WriteItemAsync(PriceListItem item, PriceSnapshot? before, PriceSnapshot? after, string? reason, CancellationToken cancellationToken) =>
        WriteAsync(
            new PriceListHistory { PriceListId = item.PriceListId, PriceListItemId = item.Id, ProductId = item.ProductId },
            item.TenantId,
            before,
            after,
            reason,
            cancellationToken);

    private Task WriteSpecialAsync(CustomerSpecialPrice special, PriceSnapshot? before, PriceSnapshot? after, string? reason, CancellationToken cancellationToken) =>
        WriteAsync(
            new PriceListHistory { CustomerSpecialPriceId = special.Id, ProductId = special.ProductId },
            special.TenantId,
            before,
            after,
            reason,
            cancellationToken);

    private Task WriteAsync(PriceListHistory keys, Guid? tenantId, PriceSnapshot? before, PriceSnapshot? after, string? reason, CancellationToken cancellationToken)
    {
        var row = new PriceListHistory
        {
            PriceListId = keys.PriceListId,
            PriceListItemId = keys.PriceListItemId,
            CustomerSpecialPriceId = keys.CustomerSpecialPriceId,
            ProductId = keys.ProductId,
            OldPrice = before?.Price,
            NewPrice = after?.Price,
            OldDiscountCascade = before?.DiscountCascade,
            NewDiscountCascade = after?.DiscountCascade,
            EffectiveAt = clock.UtcNow,
            ChangedByUserId = currentUser.UserId,
            Reason = reason,
        };
        row.AssignTenant(tenantId);
        return histories.AddAsync(row, cancellationToken);
    }
}
