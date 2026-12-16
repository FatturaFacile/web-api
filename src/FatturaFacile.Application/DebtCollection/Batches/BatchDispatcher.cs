// <copyright file="BatchDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Dispatch;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>
/// Bulk dispatch: a batch groups the notices queued together, every notice is sent in turn, and the counters of the batch tell how many
/// went out and how many failed so that the failures can be retried. The notices are sent inside the request; there is no queue worker
/// (Laravel queues one job per notice).
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="notices">The notices.</param>
/// <param name="dispatcher">The notice dispatcher.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BatchDispatcher(
    IRepository<DunningBatch> batches,
    IRepository<DunningNotice> notices,
    NoticeDispatcher dispatcher,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Queues notices in a new batch and sends them.</summary>
    /// <param name="noticeIds">The notices.</param>
    /// <param name="channel">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch after the attempt.</returns>
    public Task<DunningBatch> CreateAsync(IReadOnlyList<Guid> noticeIds, string channel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(noticeIds);
        return CreateCoreAsync(noticeIds, channel, cancellationToken);
    }

    /// <summary>Queues the failed notices of a batch again and sends them.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the batch is settled.</returns>
    public Task RetryAsync(DunningBatch batch, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return RetryCoreAsync(batch, cancellationToken);
    }

    private static bool IsSent(string status) =>
        string.Equals(status, DunningNoticeStatuses.Sent, StringComparison.Ordinal) || string.Equals(status, DunningNoticeStatuses.Delivered, StringComparison.Ordinal);

    private static string FinalStatus(int sent, int failed) => (failed, sent) switch
    {
        (0, _) => DunningBatchStatuses.Completed,
        (_, 0) => DunningBatchStatuses.Failed,
        _ => DunningBatchStatuses.Partial,
    };

    private async Task<DunningBatch> CreateCoreAsync(IReadOnlyList<Guid> noticeIds, string channel, CancellationToken cancellationToken)
    {
        if (!DunningChannels.All.Contains(channel, StringComparer.Ordinal))
        {
            throw DebtNoticeErrors.InvalidChannel(channel);
        }

        var ids = noticeIds.Distinct().ToList();
        var found = await notices.ListAsync(n => ids.Contains(n.Id), cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found.Count != ids.Count)
        {
            throw DebtNoticeErrors.NoticesNotFound();
        }

        if (found.Any(n => !DunningNoticeStatuses.Batchable.Contains(n.Status, StringComparer.Ordinal)))
        {
            throw DebtNoticeErrors.NoticeNotSendable();
        }

        var batch = new DunningBatch { Channel = channel, Status = DunningBatchStatuses.Pending, Total = found.Count };
        await batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var notice in found)
        {
            notice.BatchId = batch.Id;
            notice.Channel = channel;
            notice.Status = DunningNoticeStatuses.Queued;
            notice.Error = null;
            notices.Update(notice);
        }

        await RunAsync(batch, ids, cancellationToken).ConfigureAwait(false);
        return batch;
    }

    private async Task RetryCoreAsync(DunningBatch batch, CancellationToken cancellationToken)
    {
        var failed = await notices.ListAsync(n => n.BatchId == batch.Id && n.Status == DunningNoticeStatuses.Failed, cancellationToken).ConfigureAwait(false);
        if (failed.Count == 0)
        {
            throw DebtNoticeErrors.BatchNotRetryable();
        }

        foreach (var notice in failed)
        {
            notice.Status = DunningNoticeStatuses.Queued;
            notice.Error = null;
            notices.Update(notice);
        }

        batch.Status = DunningBatchStatuses.Processing;
        batch.Failed = 0;
        batch.CompletedAt = null;
        await RunAsync(batch, [.. failed.Select(n => n.Id)], cancellationToken).ConfigureAwait(false);
    }

    private async Task RunAsync(DunningBatch batch, IReadOnlyList<Guid> noticeIds, CancellationToken cancellationToken)
    {
        batch.Status = DunningBatchStatuses.Processing;
        batch.StartedAt ??= clock.UtcNow;
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var id in noticeIds)
        {
            var notice = await notices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            if (notice is not null && string.Equals(notice.Status, DunningNoticeStatuses.Queued, StringComparison.Ordinal))
            {
                await dispatcher.SendAsync(notice, channel: null, cancellationToken).ConfigureAwait(false);
            }
        }

        await SettleAsync(batch, cancellationToken).ConfigureAwait(false);
    }

    private async Task SettleAsync(DunningBatch batch, CancellationToken cancellationToken)
    {
        var own = await notices.ListAsync(n => n.BatchId == batch.Id, cancellationToken).ConfigureAwait(false);
        var sent = own.Count(n => IsSent(n.Status));
        var failed = own.Count(n => string.Equals(n.Status, DunningNoticeStatuses.Failed, StringComparison.Ordinal));
        var queued = own.Count(n => string.Equals(n.Status, DunningNoticeStatuses.Queued, StringComparison.Ordinal));
        batch.Sent = sent;
        batch.Failed = failed;
        if (queued == 0)
        {
            batch.Status = FinalStatus(sent, failed);
            batch.CompletedAt = clock.UtcNow;
        }
        else
        {
            batch.Status = DunningBatchStatuses.Processing;
        }

        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
