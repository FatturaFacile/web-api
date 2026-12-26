// <copyright file="CreateWorkflowEscalationRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>Handles <see cref="CreateWorkflowEscalationRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="writer">The writer.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateWorkflowEscalationRuleCommandHandler(
    IRepository<WorkflowEscalationRule> rules,
    WorkflowEscalationRuleWriter writer,
    ITenantProvider tenant,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWorkflowEscalationRuleCommand, WorkflowEscalationRuleDto>
{
    /// <inheritdoc/>
    public Task<WorkflowEscalationRuleDto> Handle(CreateWorkflowEscalationRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowEscalationRuleDto> HandleCoreAsync(CreateWorkflowEscalationRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = new WorkflowEscalationRule();
        rule.AssignTenant(tenant.TenantId);
        await writer.ApplyAsync(rule, request.Fields, cancellationToken).ConfigureAwait(false);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowEscalationRuleDto>(rule);
    }
}
