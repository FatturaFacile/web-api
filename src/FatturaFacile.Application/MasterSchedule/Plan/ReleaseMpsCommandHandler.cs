// <copyright file="ReleaseMpsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Plan;

/// <summary>Handles <see cref="ReleaseMpsCommand"/>.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="horizons">The horizons.</param>
/// <param name="schedules">The schedules.</param>
/// <param name="buckets">The buckets.</param>
/// <param name="recalculator">The recalculation.</param>
/// <param name="validator">The checks.</param>
/// <param name="lines">The released receipts.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ReleaseMpsCommandHandler(
    MpsStore store,
    IRepository<MpsPlanningHorizon> horizons,
    IRepository<MpsItemSchedule> schedules,
    IRepository<MpsTimeBucket> buckets,
    MpsRecalculator recalculator,
    MpsReleaseValidator validator,
    MpsLineWriter lines,
    IDateTimeProvider clock)
    : IRequestHandler<ReleaseMpsCommand, MpsReleaseResultDto>
{
    /// <inheritdoc/>
    public Task<MpsReleaseResultDto> Handle(ReleaseMpsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MpsReleaseResultDto> HandleCoreAsync(ReleaseMpsCommand request, CancellationToken cancellationToken)
    {
        var horizon = await store.HorizonAsync(request.HorizonId, cancellationToken).ConfigureAwait(false);

        // A release works on a fresh plan: a stale projection could hide a shortage.
        _ = await recalculator.RecalculateAsync(horizon, cancellationToken).ConfigureAwait(false);
        var ids = MpsIds.Parse(request.ScheduleIds);
        var validation = await validator.ValidateAsync(horizon, ids, cancellationToken).ConfigureAwait(false);
        if (!validation.CanRelease)
        {
            throw MpsErrors.CannotRelease(string.Join(", ", validation.Blocking));
        }

        if (validation.RequiresAcknowledgement && !request.AcknowledgeWarnings)
        {
            throw MpsErrors.AcknowledgementRequired();
        }

        var planned = (await store.SchedulesAsync(horizon.Id, cancellationToken).ConfigureAwait(false))
            .Where(s => ids.Count == 0 || ids.Contains(s.Id)).ToList();
        var cells = await store.BucketsAsync(horizon.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var count = 0;
        var total = 0m;
        foreach (var schedule in planned)
        {
            foreach (var bucket in cells[schedule.Id])
            {
                if (bucket.ConfirmedMpsReceiptQty is > 0m)
                {
                    bucket.IsFrozen = true;
                    bucket.ReleasedAt ??= now;
                    count++;
                    total += bucket.ConfirmedMpsReceiptQty.Value;
                }
                else if (bucket.ReleasedAt is not null)
                {
                    bucket.ReleasedAt = null;
                }
                else
                {
                    continue;
                }

                buckets.Update(bucket);
                await lines.ReplaceAsync(schedule, bucket, cancellationToken).ConfigureAwait(false);
            }

            schedule.Status = MpsVocabulary.ReleasedToMrp;
            schedules.Update(schedule);
        }

        horizon.ReleasedAt = now;
        horizons.Update(horizon);
        return new(count, total, planned.Count, validation);
    }
}
