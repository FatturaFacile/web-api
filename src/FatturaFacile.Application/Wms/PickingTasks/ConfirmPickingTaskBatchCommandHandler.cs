// <copyright file="ConfirmPickingTaskBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Handles <see cref="ConfirmPickingTaskBatchCommand"/>.</summary>
/// <param name="execution">The pick run.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmPickingTaskBatchCommandHandler(PickExecutionService execution, PickingTaskReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<ConfirmPickingTaskBatchCommand, PickingTaskDto>
{
    /// <inheritdoc />
    public Task<PickingTaskDto> Handle(ConfirmPickingTaskBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingTaskDto> HandleCoreAsync(ConfirmPickingTaskBatchCommand command, CancellationToken cancellationToken)
    {
        var task = await execution.TaskAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var ids = command.LineIds.Value!.Select(Guid.Parse).ToList();
        await execution.ConfirmBatchAsync(task, ids, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
