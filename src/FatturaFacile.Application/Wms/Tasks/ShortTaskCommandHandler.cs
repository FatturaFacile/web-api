// <copyright file="ShortTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="ShortTaskCommand"/>: what was handled is posted to the stock, the rest stays as remaining quantity.
/// </summary>
/// <param name="scope">The task steps.</param>
/// <param name="poster">The stock posting.</param>
/// <param name="clock">The clock.</param>
public sealed class ShortTaskCommandHandler(TaskActionScope scope, TaskStockPoster poster, IDateTimeProvider clock)
    : IRequestHandler<ShortTaskCommand, TaskDto>
{
    /// <inheritdoc/>
    public Task<TaskDto> Handle(ShortTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDto> HandleCoreAsync(ShortTaskCommand command, CancellationToken cancellationToken)
    {
        var task = await scope.LoadAsync(command.TaskId, [WmsTaskStatuses.InProgress], cancellationToken).ConfigureAwait(false);
        var quantity = command.Quantity.Value!.Value;
        if (quantity >= task.PlannedQuantity)
        {
            throw WmsErrors.TaskShortBelowPlanned(task.PlannedQuantity);
        }

        await poster.PostAsync(task, quantity, cancellationToken).ConfigureAwait(false);
        task.CompleteShort(quantity, command.Reason.Value!, clock.UtcNow);
        return await scope.SaveAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
