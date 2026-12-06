// <copyright file="UpdatePeriodCloseTaskStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Handles <see cref="UpdatePeriodCloseTaskStatusCommand"/>.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="tasks">The close task repository.</param>
/// <param name="actor">The user to record.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePeriodCloseTaskStatusCommandHandler(
    IRepository<FiscalPeriod> periods,
    IRepository<PeriodCloseTask> tasks,
    ClosingActor actor,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdatePeriodCloseTaskStatusCommand, PeriodCloseTaskDto>
{
    /// <inheritdoc/>
    public Task<PeriodCloseTaskDto> Handle(UpdatePeriodCloseTaskStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PeriodCloseTaskDto> HandleCoreAsync(UpdatePeriodCloseTaskStatusCommand command, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing();
        var task = await tasks.GetByIdAsync(command.TaskId, cancellationToken).ConfigureAwait(false);
        if (task is null || task.FiscalPeriodId != period.Id)
        {
            throw FiscalCalendarErrors.TaskMissing();
        }

        if (period.IsClosed)
        {
            throw FiscalCalendarErrors.ChecklistLocked(period.PeriodName);
        }

        task.SetStatus(command.Status.Value ?? string.Empty, command.Note.Value, actor.Id, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PeriodCloseTaskDto.From(task);
    }
}
