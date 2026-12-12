// <copyright file="StartTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="StartTaskCommand"/>: nobody else may hold the task and its wave must be released.
/// </summary>
/// <param name="scope">The task steps.</param>
/// <param name="waves">The waves.</param>
/// <param name="currentUser">The operator.</param>
/// <param name="clock">The clock.</param>
public sealed class StartTaskCommandHandler(TaskActionScope scope, IRepository<WmsWave> waves, ICurrentUserService currentUser, IDateTimeProvider clock)
    : IRequestHandler<StartTaskCommand, TaskDto>
{
    /// <inheritdoc/>
    public Task<TaskDto> Handle(StartTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDto> HandleCoreAsync(StartTaskCommand command, CancellationToken cancellationToken)
    {
        var task = await scope.LoadAsync(command.TaskId, [WmsTaskStatuses.Open, WmsTaskStatuses.Assigned], cancellationToken).ConfigureAwait(false);
        var userId = currentUser.UserId ?? throw new InvalidOperationException("A task is started by a signed in operator.");
        if (task.AssignedTo is { } assignee && assignee != userId)
        {
            throw WmsErrors.TaskAssignedToOther();
        }

        if (task.WaveId is { } waveId
            && await waves.AnyAsync(w => w.Id == waveId && w.Status == WmsWaveStatuses.Planned, cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.TaskWaveNotReleased();
        }

        task.Start(userId, clock.UtcNow);
        return await scope.SaveAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
