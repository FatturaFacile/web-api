// <copyright file="IntercompanyReconciliationResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The manual actions on a reconciliation item.
/// </summary>
/// <param name="repositories">The reconciliation records.</param>
/// <param name="books">The documents of the entities.</param>
/// <param name="comparer">The classification.</param>
/// <param name="netted">The netted amounts.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IntercompanyReconciliationResolver(
    IntercompanyReconciliationRepositories repositories,
    IntercompanyBooks books,
    IntercompanyPairComparer comparer,
    IntercompanyNettedAmounts netted,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Matches an item by hand with a supplier document of the second entity.</summary>
    /// <param name="group">The group.</param>
    /// <param name="item">The tracked item.</param>
    /// <param name="documentId">The supplier document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the item is matched.</returns>
    public Task MatchAsync(ConsolidationGroup group, IntercompanyReconciliationItem item, Guid documentId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(item);
        return MatchCoreAsync(group, item, documentId, cancellationToken);
    }

    /// <summary>Undoes the match of an item. An item that has no issued document is left as it is.</summary>
    /// <param name="item">The tracked item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the item is open again.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">When the item was written off.</exception>
    public Task UnmatchAsync(IntercompanyReconciliationItem item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (string.Equals(item.Status, IntercompanyVocabulary.WrittenOff, StringComparison.Ordinal))
        {
            throw IntercompanyErrors.ItemClosed();
        }

        if (item.ADocumentId is null)
        {
            return Task.CompletedTask;
        }

        item.BDocumentId = null;
        item.BDocumentNumber = null;
        item.BDocumentDate = null;
        item.BCurrency = null;
        item.BAmount = null;
        item.BTax = null;
        item.Status = IntercompanyVocabulary.Unmatched;
        item.AnomalyType = IntercompanyVocabulary.MissingCounterpartAnomaly;
        item.AnomalyReason = "unmatched_by_user";
        item.MatchKind = null;
        item.ResolutionReason = null;
        item.AdjustmentAmount = null;
        item.ResolvedBy = null;
        item.ResolvedAt = null;
        item.Difference = item.AAmount ?? 0m;
        return unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Disputes, writes off or adjusts an item.</summary>
    /// <param name="item">The tracked item.</param>
    /// <param name="status">The new status.</param>
    /// <param name="reason">Why.</param>
    /// <param name="adjustment">The adjustment amount, for an adjustment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the item is resolved.</returns>
    public Task ResolveAsync(IntercompanyReconciliationItem item, string status, string reason, decimal? adjustment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(status);
        ArgumentNullException.ThrowIfNull(reason);
        EnsureOpen(item);
        item.Status = status;
        item.ResolutionReason = reason;
        item.AdjustmentAmount = adjustment;
        item.ResolvedBy = currentUser.UserId;
        item.ResolvedAt = clock.UtcNow;
        return unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static void EnsureOpen(IntercompanyReconciliationItem item)
    {
        if (string.Equals(item.Status, IntercompanyVocabulary.WrittenOff, StringComparison.Ordinal) || string.Equals(item.Status, IntercompanyVocabulary.Adjusted, StringComparison.Ordinal))
        {
            throw IntercompanyErrors.ItemClosed();
        }
    }

    private async Task MatchCoreAsync(ConsolidationGroup group, IntercompanyReconciliationItem item, Guid documentId, CancellationToken cancellationToken)
    {
        EnsureOpen(item);
        if (item.ADocumentId is not { } issuedId)
        {
            throw IntercompanyErrors.ItemWithoutSource();
        }

        var options = await comparer.OptionsAsync(group, cancellationToken).ConfigureAwait(false);
        var passive = await books.ReceivedDocumentAsync(item.EntityBTenantId, documentId, cancellationToken).ConfigureAwait(false)
            ?? throw IntercompanyErrors.CounterpartMissing();
        var holders = await repositories.Items.ListAsync(i => i.BatchId == item.BatchId && i.BDocumentId == documentId && i.Id != item.Id, cancellationToken).ConfigureAwait(false);
        if (holders.Any(h => h.ADocumentId is not null))
        {
            throw IntercompanyErrors.CounterpartTaken();
        }

        var invoice = await books.IssuedDocumentAsync(item.EntityATenantId, issuedId, cancellationToken).ConfigureAwait(false)
            ?? throw IntercompanyErrors.SourceMissing();
        var batch = await repositories.Batches.GetByIdAsync(item.BatchId, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        var link = (await repositories.Links.ListAsync(l => l.GroupId == group.Id && l.SourceDocumentId == issuedId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var offset = link is null
            ? 0m
            : (await netted.ForLinksAsync([link.Id], cancellationToken).ConfigureAwait(false)).GetValueOrDefault(link.Id);

        // A supplier document that no invoice explained is listed as an item of its own: matching it consumes that item.
        foreach (var holder in holders)
        {
            var tracked = await repositories.Items.GetByIdAsync(holder.Id, cancellationToken).ConfigureAwait(false);
            if (tracked is not null)
            {
                repositories.Items.Remove(tracked);
            }
        }

        IntercompanyPairComparer.Fill(item, passive);
        await comparer.ApplyAsync(group, options, item, (invoice, offset, passive), batch.AsOfDate, cancellationToken).ConfigureAwait(false);
        item.Status = IntercompanyVocabulary.Matched;
        item.MatchKind = IntercompanyVocabulary.ManualMatch;
        item.ResolvedBy = currentUser.UserId;
        item.ResolvedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
