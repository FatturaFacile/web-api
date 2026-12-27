// <copyright file="ClaimBackgroundTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PlatformScalability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Moves a task to processing; the status is the concurrency token, so one worker wins.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="executor">The executor.</param>
/// <param name="limits">The limits.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="time">The time.</param>
public sealed class ClaimBackgroundTaskCommandHandler(IRepository<BackgroundTask> tasks, IQueryExecutor executor, PlanLimitsResolver limits, IUnitOfWork unitOfWork, TimeProvider time)
    : IRequestHandler<ClaimBackgroundTaskCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ClaimBackgroundTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(ClaimBackgroundTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (task is null || !string.Equals(task.Status, BackgroundTaskStatuses.Pending, StringComparison.Ordinal))
        {
            return false;
        }

        var plan = await limits.ResolveAsync(cancellationToken).ConfigureAwait(false);
        var running = await executor.CountAsync(tasks.Query().Where(t => t.Status == BackgroundTaskStatuses.Processing), cancellationToken).ConfigureAwait(false);
        if (running >= plan.ConcurrentHeavyJobs)
        {
            return false;
        }

        task.Status = BackgroundTaskStatuses.Processing;
        task.StartedAt = time.GetUtcNow().UtcDateTime;
        task.Attempts++;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
