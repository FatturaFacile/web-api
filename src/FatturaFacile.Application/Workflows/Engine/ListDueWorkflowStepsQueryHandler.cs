// <copyright file="ListDueWorkflowStepsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>Handles <see cref="ListDueWorkflowStepsQuery"/>.</summary>
/// <param name="steps">The steps.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class ListDueWorkflowStepsQueryHandler(
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowNode> nodes,
    IQueryExecutor executor,
    IDateTimeProvider clock)
    : IRequestHandler<ListDueWorkflowStepsQuery, IReadOnlyList<Guid>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<Guid>> Handle(ListDueWorkflowStepsQuery request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var graph = nodes.Query();
        var ruled = graph.Where(n => n.EscalationRuleId != null).Select(n => n.Id);
        var pending = steps.Query().Where(s => s.Status == WorkflowStepStatuses.Pending);
        var overdue = pending.Where(s => s.DueAt != null && s.DueAt <= now).Select(s => s.Id);
        var waiting = pending
            .Where(s => (s.RemindedAt == null || s.EscalatedAt == null) && ruled.Contains(s.WorkflowNodeId))
            .Select(s => s.Id);
        var due = pending
            .Where(s => overdue.Contains(s.Id) || waiting.Contains(s.Id))
            .OrderBy(s => s.DueAt)
            .ThenBy(s => s.Id)
            .Select(s => s.Id);
        return executor.ToListAsync(due, cancellationToken);
    }
}
