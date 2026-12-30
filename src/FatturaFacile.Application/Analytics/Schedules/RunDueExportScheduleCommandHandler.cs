// <copyright file="RunDueExportScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Moves the next run forward first, so that a crash does not repeat the delivery, then runs.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="executor">The executor.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class RunDueExportScheduleCommandHandler(
    IRepository<ExportSchedule> schedules,
    ScheduleExecutor executor,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<RunDueExportScheduleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RunDueExportScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var schedule = await schedules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (schedule is not { IsActive: true, NextRunAt: { } due } || due > now)
        {
            return false;
        }

        ScheduleTimes.Plan(schedule, now);
        schedules.Update(schedule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await executor.ExecuteAsync(schedule, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
