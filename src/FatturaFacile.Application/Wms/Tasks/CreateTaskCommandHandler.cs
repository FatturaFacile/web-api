// <copyright file="CreateTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="CreateTaskCommand"/>: the task is open, or assigned when it is created for an operator.
/// </summary>
/// <param name="tasks">The tasks.</param>
/// <param name="guard">The task rules.</param>
/// <param name="reader">The task presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateTaskCommandHandler(IRepository<WmsTask> tasks, TaskGuard guard, TaskReader reader, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateTaskCommand, TaskDto>
{
    /// <inheritdoc/>
    public Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDto> HandleCoreAsync(CreateTaskCommand command, CancellationToken cancellationToken)
    {
        var warehouseId = command.WarehouseId.Value!.Value;
        var type = command.TaskType.Value!;
        var stockItemId = command.StockItemId.Value;
        var source = command.SourceBinId.Value;
        var destination = command.DestinationBinId.Value;
        await guard.EnsureRouteAsync(warehouseId, type, stockItemId, source, destination, cancellationToken).ConfigureAwait(false);
        if (command.AssignedTo.Value is { } user)
        {
            await guard.EnsureMemberAsync(user, cancellationToken).ConfigureAwait(false);
        }

        var task = new WmsTask(warehouseId, type, command.PlannedQuantity.Value!.Value);
        task.AssignTenant(tenants.TenantId);
        task.Route(stockItemId, source, destination);
        task.Schedule(command.Priority.Value ?? WmsTask.DefaultPriority, command.Reference.Value, command.DueAt.Value, command.Notes.Value);
        task.Assign(command.AssignedTo.Value);
        await tasks.AddAsync(task, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentOneAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
