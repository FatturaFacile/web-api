// <copyright file="RevisionLifecycle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Retires and releases the revisions of an affected item.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="affectedItems">The affected items.</param>
/// <param name="items">The items.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevisionLifecycle(
    IRepository<ItemRevision> revisions,
    IRepository<AffectedItem> affectedItems,
    IRepository<ManufacturingItem> items,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Finds a revision of an item by its label.</summary>
    /// <param name="itemId">The item.</param>
    /// <param name="label">The label.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revision, if any.</returns>
    public async Task<ItemRevision?> FindAsync(Guid itemId, string label, CancellationToken cancellationToken) =>
        (await revisions.ListAsync(r => r.ItemId == itemId && r.Revision == label, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>Reads the inventory item of a manufacturing item.</summary>
    /// <param name="itemId">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inventory item, if any.</returns>
    public async Task<Guid?> StockItemOfAsync(Guid itemId, CancellationToken cancellationToken) =>
        (await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false))?.StockItemId;

    /// <summary>Retires the released revisions of an item and saves them: only one revision of an item can be released for production.</summary>
    /// <param name="itemId">The item.</param>
    /// <param name="keepInUse">The choice to use up the stock with the old revision.</param>
    /// <param name="immediate">The choice to watermark the drawings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revisions, the latest first.</returns>
    internal async Task<IReadOnlyList<ItemRevision>> RetireAsync(Guid itemId, bool keepInUse, bool immediate, CancellationToken cancellationToken)
    {
        var previous = await revisions.ListAsync(r => r.ItemId == itemId && r.Status == PlmVocabulary.Released, cancellationToken).ConfigureAwait(false);
        foreach (var revision in previous)
        {
            revision.Status = keepInUse ? PlmVocabulary.Released : PlmVocabulary.Obsolete;
            revision.LifecycleState = keepInUse ? PlmVocabulary.PhaseOutUseUpStock : PlmVocabulary.ObsoleteBlocked;
            revision.ObsoletedAt = keepInUse ? null : clock.UtcNow;
            revision.MesDrawingObsoleteWatermark = immediate || !keepInUse;
            revisions.Update(revision);
        }

        if (previous.Count > 0)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return [.. previous.OrderByDescending(r => r.ReleasedAt)];
    }

    /// <summary>Releases the new revision.</summary>
    /// <param name="order">The order.</param>
    /// <param name="affected">The affected item.</param>
    /// <param name="target">The existing draft.</param>
    /// <param name="previous">The retired revisions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revision.</returns>
    internal async Task<ItemRevision> ReleaseTargetAsync(
        ChangeOrder order,
        AffectedItem affected,
        ItemRevision? target,
        IReadOnlyList<ItemRevision> previous,
        CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var revision = target ?? new ItemRevision
        {
            ItemId = affected.ItemId,
            Revision = affected.ToRevision,
            EngineeringPartNumber = (await items.GetByIdAsync(affected.ItemId, cancellationToken).ConfigureAwait(false))?.ItemCode,
        };
        revision.Status = PlmVocabulary.Released;
        revision.LifecycleState = PlmVocabulary.ReleasedForProduction;
        revision.ParentRevisionId ??= previous.Count > 0 ? previous[0].Id : null;
        revision.ChangeSummary = affected.ChangeSummary ?? order.Title;
        revision.ChangeOrderId = order.Id;
        revision.EffectiveFrom = affected.EffectiveDate ?? order.EffectiveDate ?? DateOnly.FromDateTime(now);
        revision.ReleasedAt = now;
        revision.MesDrawingObsoleteWatermark = false;
        if (target is null)
        {
            await revisions.AddAsync(revision, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            revisions.Update(revision);
        }

        return revision;
    }

    /// <summary>Links the retired revisions and the affected item to the new one and saves.</summary>
    /// <param name="affected">The affected item.</param>
    /// <param name="previous">The retired revisions.</param>
    /// <param name="revision">The new revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    internal async Task LinkAsync(AffectedItem affected, IReadOnlyList<ItemRevision> previous, ItemRevision revision, CancellationToken cancellationToken)
    {
        foreach (var old in previous)
        {
            old.SupersededByRevisionId = revision.Id;
            revisions.Update(old);
        }

        affected.FromRevisionId = previous.Count > 0 ? previous[0].Id : null;
        affected.TargetRevisionId = revision.Id;
        affectedItems.Update(affected);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
