// <copyright file="DeleteTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="DeleteTaskCommand"/> (soft delete).
/// </summary>
/// <param name="tasks">The tasks.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteTaskCommandHandler(IRepository<WmsTask> tasks, IUnitOfWork unitOfWork) : IRequestHandler<DeleteTaskCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteTaskCommand command, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(command.TaskId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.TaskNotFound();
        if (task.Status is not (WmsTaskStatuses.Open or WmsTaskStatuses.Cancelled))
        {
            throw WmsErrors.TaskNotDeletable(task.Status);
        }

        tasks.Remove(task);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
