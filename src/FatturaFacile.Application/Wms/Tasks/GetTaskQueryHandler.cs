// <copyright file="GetTaskQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="GetTaskQuery"/>.
/// </summary>
/// <param name="tasks">The tasks.</param>
/// <param name="reader">The task presenter.</param>
public sealed class GetTaskQueryHandler(IRepository<WmsTask> tasks, TaskReader reader) : IRequestHandler<GetTaskQuery, TaskDto>
{
    /// <inheritdoc/>
    public Task<TaskDto> Handle(GetTaskQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDto> HandleCoreAsync(GetTaskQuery request, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(request.TaskId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.TaskNotFound();
        return await reader.PresentOneAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
