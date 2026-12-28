// <copyright file="DeleteWorkflowEscalationRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>Handles <see cref="DeleteWorkflowEscalationRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="definitions">The definitions; deleted ones no longer hold a rule.</param>
/// <param name="executor">The query executor.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWorkflowEscalationRuleCommandHandler(
    IRepository<WorkflowEscalationRule> rules,
    IRepository<WorkflowNode> nodes,
    IRepository<WorkflowDefinition> definitions,
    IQueryExecutor executor,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteWorkflowEscalationRuleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteWorkflowEscalationRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteWorkflowEscalationRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.EscalationRuleNotFound();
        var id = rule.Id;
        var used =
            from node in nodes.Query()
            where node.EscalationRuleId == id
            join definition in definitions.Query() on node.WorkflowDefinitionId equals definition.Id
            select node.Id;
        if (await executor.CountAsync(used, cancellationToken).ConfigureAwait(false) > 0)
        {
            throw WorkflowErrors.EscalationRuleInUse();
        }

        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
