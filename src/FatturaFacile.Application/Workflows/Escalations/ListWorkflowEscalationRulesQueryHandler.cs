// <copyright file="ListWorkflowEscalationRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>Handles <see cref="ListWorkflowEscalationRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWorkflowEscalationRulesQueryHandler(IRepository<WorkflowEscalationRule> rules, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListWorkflowEscalationRulesQuery, GridResult<WorkflowEscalationRuleDto>>
{
    private static readonly GridColumnMap<WorkflowEscalationRule> _columns = new GridColumnMap<WorkflowEscalationRule>()
        .Add("id", r => r.Id)
        .Add("name", r => r.Name)
        .Add("reminder_hours", r => r.ReminderHours)
        .Add("escalation_hours", r => r.EscalationHours)
        .Add("escalate_to_type", r => r.EscalateToType)
        .Add("auto_action", r => r.AutoAction)
        .Add("created_at", r => r.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<WorkflowEscalationRuleDto>> Handle(ListWorkflowEscalationRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WorkflowEscalationRuleDto>> HandleCoreAsync(ListWorkflowEscalationRulesQuery request, CancellationToken cancellationToken)
    {
        var ordered = rules.Query().OrderBy(r => r.Name).ThenBy(r => r.Id);
        var result = await grid.ExecuteAsync(ordered, _columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<WorkflowEscalationRuleDto>);
    }
}
