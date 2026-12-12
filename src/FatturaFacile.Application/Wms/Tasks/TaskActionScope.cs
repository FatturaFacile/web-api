// <copyright file="TaskActionScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// The shared part of the operator steps: loading the task in an allowed status and saving it.
/// </summary>
/// <param name="tasks">The tasks.</param>
/// <param name="reader">The task presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TaskActionScope(IRepository<WmsTask> tasks, TaskReader reader, IUnitOfWork unitOfWork)
{
    /// <summary>Loads a task whose status allows the step.</summary>
    /// <param name="taskId">The task.</param>
    /// <param name="allowed">The allowed statuses.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked task.</returns>
    public Task<WmsTask> LoadAsync(Guid taskId, IReadOnlyList<string> allowed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(allowed);
        return LoadCoreAsync(taskId, allowed, cancellationToken);
    }

    /// <summary>Saves the step; a concurrent change of the task is refused with a conflict.</summary>
    /// <param name="task">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented task.</returns>
    public async Task<TaskDto> SaveAsync(WmsTask task, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentOneAsync(task, cancellationToken).ConfigureAwait(false);
    }

    private async Task<WmsTask> LoadCoreAsync(Guid taskId, IReadOnlyList<string> allowed, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(taskId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.TaskNotFound();
        return allowed.Contains(task.Status, StringComparer.Ordinal) ? task : throw WmsErrors.TaskInvalidTransition(task.Status);
    }
}
