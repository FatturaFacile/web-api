// <copyright file="GetPickingTaskQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Handles <see cref="GetPickingTaskQuery"/>.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="reader">The reader.</param>
public sealed class GetPickingTaskQueryHandler(IRepository<PickingTask> tasks, PickingTaskReader reader) : IRequestHandler<GetPickingTaskQuery, PickingTaskDto>
{
    /// <inheritdoc />
    public Task<PickingTaskDto> Handle(GetPickingTaskQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingTaskDto> HandleCoreAsync(GetPickingTaskQuery request, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingTaskNotFound();
        return await reader.DetailAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
