// <copyright file="UpdateTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="UpdateTaskCommand"/>: only an open or assigned task changes, and the route is checked with the values it will
/// have after the change. Sending the operator assigns the task, sending null puts it back in the queue.
/// </summary>
/// <param name="tasks">The tasks.</param>
/// <param name="guard">The task rules.</param>
/// <param name="reader">The task presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateTaskCommandHandler(IRepository<WmsTask> tasks, TaskGuard guard, TaskReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateTaskCommand, TaskDto>
{
    /// <inheritdoc/>
    public Task<TaskDto> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDto> HandleCoreAsync(UpdateTaskCommand command, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(command.TaskId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.TaskNotFound();
        if (task.Status is not (WmsTaskStatuses.Open or WmsTaskStatuses.Assigned))
        {
            throw WmsErrors.TaskNotEditable(task.Status);
        }

        var stockItemId = command.StockItemId.Or(task.StockItemId);
        var source = command.SourceBinId.Or(task.SourceBinId);
        var destination = command.DestinationBinId.Or(task.DestinationBinId);
        await guard.EnsureRouteAsync(task.WarehouseId, task.TaskType, stockItemId, source, destination, cancellationToken).ConfigureAwait(false);
        if (command.AssignedTo.HasValue)
        {
            if (command.AssignedTo.Value is { } user)
            {
                await guard.EnsureMemberAsync(user, cancellationToken).ConfigureAwait(false);
            }

            task.Assign(command.AssignedTo.Value);
        }

        task.Route(stockItemId, source, destination);
        task.Schedule(
            command.Priority.Value ?? task.Priority,
            command.Reference.Or(task.Reference),
            command.DueAt.Or(task.DueAt),
            command.Notes.Or(task.Notes));
        task.Plan(command.PlannedQuantity.Value ?? task.PlannedQuantity);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentOneAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
