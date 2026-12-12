// <copyright file="GetRmaSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.RmaEngine;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// Handles <see cref="GetRmaSummaryQuery"/> (Laravel "GetRmaInspectionQueueQuery::summary"): how many returns wait in every stage, how
/// many of them are older than five days, and what was settled and refunded this month.
/// </summary>
/// <param name="narrower">The filters of the queue.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class GetRmaSummaryQueryHandler(RmaQueueNarrower narrower, IQueryExecutor executor, IDateTimeProvider clock) : IRequestHandler<GetRmaSummaryQuery, RmaSummaryDto>
{
    /// <summary>The days after which a waiting return counts as overdue.</summary>
    public const int OverdueAfterDays = 5;

    /// <inheritdoc/>
    public Task<RmaSummaryDto> Handle(GetRmaSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaSummaryDto> HandleCoreAsync(GetRmaSummaryQuery request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var overdue = now.AddDays(-OverdueAfterDays);
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var source = await narrower.NarrowAsync(request.Filter.WithoutStatus(), cancellationToken).ConfigureAwait(false);

        async Task<RmaStageDto> StageAsync(string stage)
        {
            var statuses = RmaEngineStatuses.Stages[stage].ToArray();
            var held = source.Where(r => statuses.Contains(r.Status));
            var count = await executor.CountAsync(held, cancellationToken).ConfigureAwait(false);
            var late = await executor.CountAsync(held.Where(r => r.RequestedAt < overdue), cancellationToken).ConfigureAwait(false);
            return new RmaStageDto(count, late);
        }

        var settled = await executor.ToListAsync(source.Where(r => r.Status == RmaEngineStatuses.Settled && r.SettledAt >= monthStart), cancellationToken).ConfigureAwait(false);
        return new RmaSummaryDto(
            await StageAsync("pending_approval").ConfigureAwait(false),
            await StageAsync("in_transit").ConfigureAwait(false),
            await StageAsync("awaiting_inspection").ConfigureAwait(false),
            await StageAsync("ready_for_settlement").ConfigureAwait(false),
            settled.Count,
            settled.Sum(r => r.TotalRefundAmount));
    }
}
