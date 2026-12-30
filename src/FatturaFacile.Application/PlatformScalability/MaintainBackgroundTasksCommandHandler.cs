// <copyright file="MaintainBackgroundTasksCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Domain.PlatformScalability;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Fails abandoned tasks, removes the expired ones with their files and returns the pending ones, oldest first.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="files">The files.</param>
/// <param name="executor">The executor.</param>
/// <param name="options">The options.</param>
/// <param name="time">The time.</param>
public sealed class MaintainBackgroundTasksCommandHandler(IRepository<BackgroundTask> tasks, IDataExportFileStore files, IQueryExecutor executor, IOptions<PlatformScaleOptions> options, TimeProvider time)
    : IRequestHandler<MaintainBackgroundTasksCommand, IReadOnlyList<Guid>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<Guid>> Handle(MaintainBackgroundTasksCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<Guid>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var staleBefore = now.AddMinutes(-options.Value.StaleMinutes);
        var stale = await executor.ToListAsync(tasks.Query().Where(t => t.Status == BackgroundTaskStatuses.Processing && t.StartedAt < staleBefore).Select(t => t.Id), cancellationToken).ConfigureAwait(false);
        foreach (var id in stale)
        {
            var task = await tasks.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            task!.Status = BackgroundTaskStatuses.Failed;
            task.ErrorCode = "task_abandoned";
            task.ErrorMessage = "The task was interrupted and did not finish.";
            task.FinishedAt = now;
            task.ExpiresAt = now.AddDays(options.Value.RetentionDays);
        }

        var expired = await executor.ToListAsync(tasks.Query().Where(t => t.ExpiresAt < now), cancellationToken).ConfigureAwait(false);
        foreach (var task in expired)
        {
            foreach (var path in new[] { task.InputPath, task.ArtifactPath, task.ErrorReportPath }.OfType<string>())
            {
                await files.DeleteAsync(path, cancellationToken).ConfigureAwait(false);
            }

            tasks.Remove(task);
        }

        return await executor.ToListAsync(tasks.Query().Where(t => t.Status == BackgroundTaskStatuses.Pending).OrderBy(t => t.Id).Select(t => t.Id), cancellationToken).ConfigureAwait(false);
    }
}
