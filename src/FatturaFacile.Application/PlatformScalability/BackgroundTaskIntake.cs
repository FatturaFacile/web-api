// <copyright file="BackgroundTaskIntake.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PlatformScalability;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Queues a new task: backlog ceiling, title, owner and audit.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="executor">The query executor.</param>
/// <param name="limits">The plan limits.</param>
/// <param name="currentUser">The user.</param>
/// <param name="translator">The translator.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="options">The settings.</param>
public sealed class BackgroundTaskIntake(
    IRepository<BackgroundTask> tasks,
    IQueryExecutor executor,
    PlanLimitsResolver limits,
    ICurrentUserService currentUser,
    ITranslator translator,
    IAuditLedger ledger,
    IOptions<PlatformScaleOptions> options)
{
    /// <summary>Refuses a tenant with too many waiting tasks.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The limits of the plan.</returns>
    /// <exception cref="Exceptions.TooManyRequestsException">Too many tasks are waiting.</exception>
    public async Task<PlanLimits> EnsureCapacityAsync(CancellationToken cancellationToken)
    {
        var max = options.Value.MaxQueuedTasks;
        var active = tasks.Query().Where(t => t.Status == BackgroundTaskStatuses.Pending || t.Status == BackgroundTaskStatuses.Processing);
        return await executor.CountAsync(active, cancellationToken).ConfigureAwait(false) >= max
            ? throw PlatformScaleErrors.QueueFull(max)
            : await limits.ResolveAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Adds a task of the current user.</summary>
    /// <param name="task">The task.</param>
    /// <param name="titleKey">"export" or "import".</param>
    /// <param name="resource">The dataset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task; stored with the changes of the caller.</returns>
    /// <exception cref="ForbiddenAccessException">There is no user.</exception>
    public Task AddAsync(BackgroundTask task, string titleKey, string resource, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(task);
        return AddCoreAsync(task, titleKey, resource, cancellationToken);
    }

    private async Task AddCoreAsync(BackgroundTask task, string titleKey, string resource, CancellationToken cancellationToken)
    {
        task.UserId = currentUser.UserId ?? throw new ForbiddenAccessException("platform_task_user_required", "A task needs a user.");
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["resource"] = resource };
        task.Title = await translator.TranslateAsync("scalability.titles." + titleKey, locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? ((string.Equals(titleKey, "import", StringComparison.Ordinal) ? "Import of " : "Export of ") + resource);
        await tasks.AddAsync(task, cancellationToken).ConfigureAwait(false);
        await ledger.AppendAsync(PlatformScaleAudit.Entry(PlatformScaleAudit.Requested, task.Id), cancellationToken).ConfigureAwait(false);
    }
}
