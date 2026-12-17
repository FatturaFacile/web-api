// <copyright file="MpsLineWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>Keeps the released receipt of a bucket in step.</summary>
/// <param name="lines">The released receipts.</param>
/// <param name="clock">The clock.</param>
public sealed class MpsLineWriter(IRepository<MpsLine> lines, IDateTimeProvider clock)
{
    /// <summary>Replaces the line of a bucket; no line without a positive receipt.</summary>
    /// <param name="schedule">The item schedule.</param>
    /// <param name="bucket">The bucket.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReplaceAsync(MpsItemSchedule schedule, MpsTimeBucket bucket, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        ArgumentNullException.ThrowIfNull(bucket);
        return ReplaceAsyncCoreAsync(schedule, bucket, cancellationToken);
    }

    private async Task ReplaceAsyncCoreAsync(MpsItemSchedule schedule, MpsTimeBucket bucket, CancellationToken cancellationToken)
    {
        var bucketId = bucket.Id;
        foreach (var line in await lines.ListAsync(l => l.BucketId == bucketId, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        if (bucket.ConfirmedMpsReceiptQty is not > 0m)
        {
            return;
        }

        await lines.AddAsync(
            new MpsLine
            {
                MfgItemId = schedule.MfgItemId,
                DueDate = bucket.PeriodStart,
                Quantity = bucket.ConfirmedMpsReceiptQty.Value,
                HorizonId = bucket.HorizonId,
                ScheduleId = schedule.Id,
                BucketId = bucket.Id,
                ReleasedAt = bucket.ReleasedAt ?? clock.UtcNow,
            },
            cancellationToken).ConfigureAwait(false);
    }
}
