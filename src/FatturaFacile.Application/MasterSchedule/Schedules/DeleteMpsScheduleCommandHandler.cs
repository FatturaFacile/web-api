// <copyright file="DeleteMpsScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Schedules;

/// <summary>Handles <see cref="DeleteMpsScheduleCommand"/>.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="schedules">The schedules.</param>
/// <param name="buckets">The buckets.</param>
/// <param name="recalculator">The recalculation.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteMpsScheduleCommandHandler(
    MpsStore store,
    IRepository<MpsItemSchedule> schedules,
    IRepository<MpsTimeBucket> buckets,
    MpsRecalculator recalculator,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteMpsScheduleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteMpsScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteMpsScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = await store.ScheduleAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(schedule.Status, MpsVocabulary.ReleasedToMrp, StringComparison.Ordinal))
        {
            throw MpsErrors.ScheduleReleased();
        }

        var horizon = await store.HorizonAsync(schedule.HorizonId, cancellationToken).ConfigureAwait(false);
        var scheduleId = schedule.Id;
        foreach (var bucket in await buckets.ListAsync(b => b.ScheduleId == scheduleId, cancellationToken).ConfigureAwait(false))
        {
            buckets.Remove(bucket);
        }

        schedules.Remove(schedule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await recalculator.RecalculateAsync(horizon, cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
