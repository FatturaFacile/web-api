// <copyright file="CancelTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="CancelTaskCommand"/>.
/// </summary>
/// <param name="scope">The task steps.</param>
/// <param name="clock">The clock.</param>
public sealed class CancelTaskCommandHandler(TaskActionScope scope, IDateTimeProvider clock) : IRequestHandler<CancelTaskCommand, TaskDto>
{
    /// <inheritdoc/>
    public Task<TaskDto> Handle(CancelTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDto> HandleCoreAsync(CancelTaskCommand command, CancellationToken cancellationToken)
    {
        var task = await scope.LoadAsync(command.TaskId, WmsTaskStatuses.Active, cancellationToken).ConfigureAwait(false);
        task.Cancel(clock.UtcNow);
        return await scope.SaveAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
