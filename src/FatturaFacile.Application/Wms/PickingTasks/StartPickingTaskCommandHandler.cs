// <copyright file="StartPickingTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Handles <see cref="StartPickingTaskCommand"/>.</summary>
/// <param name="execution">The pick run.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StartPickingTaskCommandHandler(PickExecutionService execution, PickingTaskReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<StartPickingTaskCommand, PickingTaskDto>
{
    /// <inheritdoc />
    public Task<PickingTaskDto> Handle(StartPickingTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingTaskDto> HandleCoreAsync(StartPickingTaskCommand command, CancellationToken cancellationToken)
    {
        var task = await execution.TaskAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await execution.StartAsync(task, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
