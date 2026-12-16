// <copyright file="DeleteScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Handles <see cref="DeleteScheduleCommand"/>.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="scheduleSteps">The steps of the schedules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteScheduleCommandHandler(IRepository<ApportionmentSchedule> schedules, IRepository<ApportionmentScheduleStep> scheduleSteps, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteScheduleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = await schedules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.ScheduleNotFound();
        var steps = await scheduleSteps.ListAsync(s => s.ApportionmentScheduleId == schedule.Id, cancellationToken).ConfigureAwait(false);
        foreach (var step in steps)
        {
            scheduleSteps.Remove(step);
        }

        schedules.Remove(schedule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
