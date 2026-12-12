// <copyright file="ClaimNextTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="ClaimNextTaskCommand"/> (Laravel "TaskService::claimNext"): first the task the operator already has in progress,
/// then the queued tasks of the operator or of nobody by priority, due date and age, never one of a planned wave. When another
/// operator takes the same task first the concurrency token refuses the save and the next task is tried. Every claim also writes the
/// claim row of the operator, read before the queue, so two claims of one operator cannot both start a task.
/// </summary>
/// <param name="tasks">The tasks.</param>
/// <param name="waves">The waves.</param>
/// <param name="executor">The query executor.</param>
/// <param name="currentUser">The operator.</param>
/// <param name="reader">The task presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="claims">The claim rows of the operators.</param>
/// <param name="tenants">The active company.</param>
/// <param name="companies">The active company branch.</param>
public sealed class ClaimNextTaskCommandHandler(
    IRepository<WmsTask> tasks,
    IRepository<WmsWave> waves,
    IQueryExecutor executor,
    ICurrentUserService currentUser,
    TaskReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IRepository<WmsOperatorClaim> claims,
    ITenantProvider tenants,
    ICompanyBranchProvider companies)
    : IRequestHandler<ClaimNextTaskCommand, TaskDto?>
{
    /// <summary>The attempts before a contended claim is reported as a conflict.</summary>
    public const int MaxAttempts = 3;

    /// <inheritdoc/>
    public Task<TaskDto?> Handle(ClaimNextTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDto?> HandleCoreAsync(ClaimNextTaskCommand command, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new InvalidOperationException("A task is claimed by a signed in operator.");
        for (var attempt = 1; attempt < MaxAttempts; attempt++)
        {
            try
            {
                return await ClaimAsync(userId, command.WarehouseId.Value, cancellationToken).ConfigureAwait(false);
            }
            catch (ConflictException)
            {
                // Another claim changed the task or the claim row first: the save forgot it, so the queue is read again.
            }
            catch (UniqueConstraintViolationException)
            {
                // The first claim of this operator ran twice at once: the other one wrote the claim row.
            }
        }

        return await ClaimAsync(userId, command.WarehouseId.Value, cancellationToken).ConfigureAwait(false);
    }

    private async Task<TaskDto?> ClaimAsync(Guid userId, Guid? warehouseId, CancellationToken cancellationToken)
    {
        // Read first: a claim committed after this read makes the save below fail.
        var key = WmsOperatorClaim.KeyOf(tenants.TenantId, companies.ActiveCompanyId, userId);
        var claim = await claims.GetByIdAsync(key, cancellationToken).ConfigureAwait(false);
        var queue = tasks.Query();
        if (warehouseId is { } warehouse)
        {
            queue = queue.Where(t => t.WarehouseId == warehouse);
        }

        var current = await executor.ToListAsync(
            queue.Where(t => t.Status == WmsTaskStatuses.InProgress && t.AssignedTo == userId).OrderBy(t => t.StartedAt).ThenBy(t => t.Id).Take(1),
            cancellationToken).ConfigureAwait(false);
        if (current.Count == 1)
        {
            return await reader.PresentOneAsync(current[0], cancellationToken).ConfigureAwait(false);
        }

        var planned = waves.Query().Where(w => w.Status == WmsWaveStatuses.Planned).Select(w => (Guid?)w.Id);
        var next = await executor.ToListAsync(
            queue.Where(t => t.Status == WmsTaskStatuses.Open || t.Status == WmsTaskStatuses.Assigned)
                .Where(t => t.AssignedTo == null || t.AssignedTo == userId)
                .Where(t => t.WaveId == null || !planned.Contains(t.WaveId))
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.DueAt == null ? 1 : 0)
                .ThenBy(t => t.DueAt)
                .ThenBy(t => t.CreatedAt)
                .ThenBy(t => t.Id)
                .Take(1),
            cancellationToken).ConfigureAwait(false);
        if (next.Count == 0)
        {
            return null;
        }

        var task = next[0];
        task.Start(userId, clock.UtcNow);
        tasks.Update(task);
        if (claim is null)
        {
            claim = new WmsOperatorClaim(tenants.TenantId, companies.ActiveCompanyId, userId);
            claim.Claim(clock.UtcNow);
            await claims.AddAsync(claim, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            claim.Claim(clock.UtcNow);
            claims.Update(claim);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentOneAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
