// <copyright file="SkipTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="SkipTaskCommand"/>.
/// </summary>
/// <param name="scope">The task steps.</param>
/// <param name="clock">The clock.</param>
public sealed class SkipTaskCommandHandler(TaskActionScope scope, IDateTimeProvider clock) : IRequestHandler<SkipTaskCommand, TaskDto>
{
    /// <inheritdoc/>
    public Task<TaskDto> Handle(SkipTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDto> HandleCoreAsync(SkipTaskCommand command, CancellationToken cancellationToken)
    {
        var task = await scope.LoadAsync(command.TaskId, WmsTaskStatuses.Active, cancellationToken).ConfigureAwait(false);
        task.Skip(command.Reason.Value!, clock.UtcNow);
        return await scope.SaveAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
