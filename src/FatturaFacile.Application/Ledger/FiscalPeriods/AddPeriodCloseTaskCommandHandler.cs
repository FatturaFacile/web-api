// <copyright file="AddPeriodCloseTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Handles <see cref="AddPeriodCloseTaskCommand"/>.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="tasks">The close task repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddPeriodCloseTaskCommandHandler(IRepository<FiscalPeriod> periods, IRepository<PeriodCloseTask> tasks, IUnitOfWork unitOfWork)
    : IRequestHandler<AddPeriodCloseTaskCommand, PeriodCloseTaskDto>
{
    /// <inheritdoc/>
    public Task<PeriodCloseTaskDto> Handle(AddPeriodCloseTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PeriodCloseTaskDto> HandleCoreAsync(AddPeriodCloseTaskCommand command, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing();
        if (period.IsClosed)
        {
            throw FiscalCalendarErrors.ChecklistLocked(period.PeriodName);
        }

        var task = new PeriodCloseTask(period.Id, command.Title.Value ?? string.Empty, command.Description.Value, command.IsBlocking.Value ?? true);
        await tasks.AddAsync(task, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PeriodCloseTaskDto.From(task);
    }
}
