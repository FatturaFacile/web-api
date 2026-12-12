// <copyright file="AssignTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="AssignTaskCommand"/>.
/// </summary>
/// <param name="scope">The task steps.</param>
/// <param name="guard">The task rules.</param>
public sealed class AssignTaskCommandHandler(TaskActionScope scope, TaskGuard guard) : IRequestHandler<AssignTaskCommand, TaskDto>
{
    /// <inheritdoc/>
    public Task<TaskDto> Handle(AssignTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDto> HandleCoreAsync(AssignTaskCommand command, CancellationToken cancellationToken)
    {
        var task = await scope.LoadAsync(command.TaskId, [WmsTaskStatuses.Open, WmsTaskStatuses.Assigned], cancellationToken).ConfigureAwait(false);
        var userId = command.UserId.Value!.Value;
        await guard.EnsureMemberAsync(userId, cancellationToken).ConfigureAwait(false);
        task.Assign(userId);
        return await scope.SaveAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
