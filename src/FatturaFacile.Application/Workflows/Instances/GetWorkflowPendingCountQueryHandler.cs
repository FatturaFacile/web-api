// <copyright file="GetWorkflowPendingCountQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Counts the open approvals.</summary>
/// <param name="tasks">The open steps.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class GetWorkflowPendingCountQueryHandler(WorkflowTaskQueries tasks, IQueryExecutor executor, IDateTimeProvider clock)
    : IRequestHandler<GetWorkflowPendingCountQuery, WorkflowPendingCountDto>
{
    /// <inheritdoc/>
    public async Task<WorkflowPendingCountDto> Handle(GetWorkflowPendingCountQuery request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var open = await tasks.OpenAsync(cancellationToken).ConfigureAwait(false);
        var pending = await executor.CountAsync(open, cancellationToken).ConfigureAwait(false);
        var overdue = await executor.CountAsync(open.Where(r => r.DueAt != null && r.DueAt < now), cancellationToken).ConfigureAwait(false);
        return new WorkflowPendingCountDto(pending, overdue);
    }
}
