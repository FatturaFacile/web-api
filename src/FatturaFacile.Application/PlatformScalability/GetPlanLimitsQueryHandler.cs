// <copyright file="GetPlanLimitsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PlatformScalability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Reads the limits and the usage of the tenant.</summary>
/// <param name="limits">The limits.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="executor">The executor.</param>
public sealed class GetPlanLimitsQueryHandler(PlanLimitsResolver limits, IRepository<BackgroundTask> tasks, IQueryExecutor executor)
    : IRequestHandler<GetPlanLimitsQuery, PlanLimitsDto>
{
    /// <inheritdoc/>
    public Task<PlanLimitsDto> Handle(GetPlanLimitsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PlanLimitsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var plan = await limits.ResolveAsync(cancellationToken).ConfigureAwait(false);
        var running = await executor.CountAsync(tasks.Query().Where(t => t.Status == BackgroundTaskStatuses.Processing), cancellationToken).ConfigureAwait(false);
        var queued = await executor.CountAsync(tasks.Query().Where(t => t.Status == BackgroundTaskStatuses.Pending), cancellationToken).ConfigureAwait(false);
        return new PlanLimitsDto(plan, new TaskUsageDto(running, queued));
    }
}
