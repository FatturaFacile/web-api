// <copyright file="ListBackgroundTasksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PlatformScalability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Lists the tasks of the user with a creation order cursor.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="currentUser">The currentUser.</param>
/// <param name="limits">The limits.</param>
/// <param name="executor">The executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBackgroundTasksQueryHandler(IRepository<BackgroundTask> tasks, ICurrentUserService currentUser, PlanLimitsResolver limits, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListBackgroundTasksQuery, TaskListDto>
{
    /// <inheritdoc/>
    public Task<TaskListDto> Handle(ListBackgroundTasksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskListDto> HandleCoreAsync(ListBackgroundTasksQuery request, CancellationToken cancellationToken)
    {
        var user = currentUser.UserId;
        var mine = tasks.Query().Where(t => t.UserId == user);
        var query = mine;
        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(t => t.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.Type))
        {
            query = query.Where(t => t.Type == request.Type);
        }

        if (Guid.TryParse(request.Cursor, out var last))
        {
            query = query.Where(t => t.Id.CompareTo(last) < 0);
        }

        var perPage = Math.Clamp(request.PerPage ?? 20, 1, 100);
        var found = await executor.ToListAsync(query.OrderByDescending(t => t.Id).Take(perPage + 1), cancellationToken).ConfigureAwait(false);
        var more = found.Count > perPage;
        var active = await executor.CountAsync(mine.Where(t => t.Status == BackgroundTaskStatuses.Pending || t.Status == BackgroundTaskStatuses.Processing), cancellationToken).ConfigureAwait(false);
        var plan = await limits.ResolveAsync(cancellationToken).ConfigureAwait(false);
        return new TaskListDto(
            mapper.Map<List<BackgroundTaskDto>>(found.Take(perPage)),
            more ? found[perPage - 1].Id.ToString("N") : null,
            more,
            active,
            plan.ConcurrentHeavyJobs);
    }
}
