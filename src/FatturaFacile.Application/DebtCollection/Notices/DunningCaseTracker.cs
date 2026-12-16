// <copyright file="DunningCaseTracker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Moves the dunning case of an open item up one level when a notice is issued and back when the notice is cancelled.</summary>
/// <param name="cases">The cases.</param>
/// <param name="notices">The notices.</param>
/// <param name="lines">The notice lines.</param>
public sealed class DunningCaseTracker(IRepository<DunningCase> cases, IRepository<DunningNotice> notices, IRepository<DunningNoticeLine> lines)
{
    /// <summary>Records that a notice was issued for an open item.</summary>
    /// <param name="notice">The notice.</param>
    /// <param name="itemId">The open item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the case is added or changed; the caller saves.</returns>
    public Task AdvanceAsync(DunningNotice notice, Guid itemId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return AdvanceCoreAsync(notice, itemId, cancellationToken);
    }

    /// <summary>Takes the case of an open item back to the last notice that is still in force.</summary>
    /// <param name="itemId">The open item.</param>
    /// <param name="cancelledNoticeId">The notice that was cancelled.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the case is changed; the caller saves.</returns>
    public async Task RewindAsync(Guid itemId, Guid cancelledNoticeId, CancellationToken cancellationToken)
    {
        var tracked = (await cases.ListAsync(c => c.ReceivableItemId == itemId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (tracked is null)
        {
            return;
        }

        var noticeIds = (await lines.ListAsync(l => l.ReceivableItemId == itemId && l.NoticeId != cancelledNoticeId, cancellationToken).ConfigureAwait(false))
            .Select(l => l.NoticeId)
            .Distinct()
            .ToList();
        var previous = (await notices.ListAsync(n => noticeIds.Contains(n.Id) && n.Status != DunningNoticeStatuses.Cancelled, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(n => n.IssuedOn)
            .ThenByDescending(n => n.Level)
            .FirstOrDefault();
        tracked.CurrentLevel = previous?.Level;
        tracked.LastNoticeOn = previous?.IssuedOn;
        tracked.DeadlineOn = previous?.NewDueDate;
        tracked.Status = DunningCaseStatuses.Open;
        cases.Update(tracked);
    }

    private async Task AdvanceCoreAsync(DunningNotice notice, Guid itemId, CancellationToken cancellationToken)
    {
        var existing = (await cases.ListAsync(c => c.ReceivableItemId == itemId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var tracked = existing ?? new DunningCase { ReceivableItemId = itemId, CustomerId = notice.CustomerId, Jurisdiction = notice.Jurisdiction, Currency = notice.Currency };
        tracked.CurrentLevel = Math.Max(tracked.CurrentLevel ?? 0, notice.Level);
        tracked.LastNoticeOn = notice.IssuedOn;
        tracked.DeadlineOn = notice.NewDueDate;
        tracked.Status = string.Equals(notice.Kind, DunningNoticeKinds.MessaInMora, StringComparison.Ordinal) ? DunningCaseStatuses.Enforcement : DunningCaseStatuses.Open;
        if (existing is null)
        {
            await cases.AddAsync(tracked, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            cases.Update(tracked);
        }
    }
}
