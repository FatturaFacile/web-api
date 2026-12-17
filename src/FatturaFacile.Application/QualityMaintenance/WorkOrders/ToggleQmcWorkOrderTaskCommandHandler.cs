// <copyright file="ToggleQmcWorkOrderTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="ToggleQmcWorkOrderTaskCommand"/>.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="desk">The work order desk.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ToggleQmcWorkOrderTaskCommandHandler(IRepository<QmcWorkOrderTask> tasks, QmcWorkOrderDesk desk, ICurrentUserService user, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ToggleQmcWorkOrderTaskCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(ToggleQmcWorkOrderTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(ToggleQmcWorkOrderTaskCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var task = await tasks.GetByIdAsync(request.TaskId, cancellationToken).ConfigureAwait(false);
        if (task is null || task.WorkOrderId != order.Id)
        {
            throw QmcErrors.WorkOrderTaskNotFound();
        }

        task.IsDone = !task.IsDone;
        task.DoneBy = task.IsDone ? user.UserId : null;
        task.DoneAt = task.IsDone ? clock.UtcNow : null;
        task.Notes = request.Notes.Value ?? task.Notes;
        tasks.Update(task);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
