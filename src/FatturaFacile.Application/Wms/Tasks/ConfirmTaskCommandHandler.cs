// <copyright file="ConfirmTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="ConfirmTaskCommand"/>: the whole planned quantity, posted to the stock inside the same transaction.
/// </summary>
/// <param name="scope">The task steps.</param>
/// <param name="poster">The stock posting.</param>
/// <param name="clock">The clock.</param>
public sealed class ConfirmTaskCommandHandler(TaskActionScope scope, TaskStockPoster poster, IDateTimeProvider clock)
    : IRequestHandler<ConfirmTaskCommand, TaskDto>
{
    /// <inheritdoc/>
    public Task<TaskDto> Handle(ConfirmTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDto> HandleCoreAsync(ConfirmTaskCommand command, CancellationToken cancellationToken)
    {
        var task = await scope.LoadAsync(command.TaskId, [WmsTaskStatuses.InProgress], cancellationToken).ConfigureAwait(false);
        var quantity = command.Quantity.Value ?? task.PlannedQuantity;
        if (quantity > task.PlannedQuantity)
        {
            throw WmsErrors.TaskOverPlanned(task.PlannedQuantity);
        }

        if (quantity < task.PlannedQuantity)
        {
            throw WmsErrors.TaskUseShort(task.PlannedQuantity);
        }

        await poster.PostAsync(task, quantity, cancellationToken).ConfigureAwait(false);
        task.Confirm(clock.UtcNow);
        return await scope.SaveAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
