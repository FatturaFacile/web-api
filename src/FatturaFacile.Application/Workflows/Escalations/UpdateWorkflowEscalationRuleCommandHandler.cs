// <copyright file="UpdateWorkflowEscalationRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>Handles <see cref="UpdateWorkflowEscalationRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="writer">The writer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateWorkflowEscalationRuleCommandHandler(
    IRepository<WorkflowEscalationRule> rules,
    WorkflowEscalationRuleWriter writer,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWorkflowEscalationRuleCommand, WorkflowEscalationRuleDto>
{
    /// <inheritdoc/>
    public Task<WorkflowEscalationRuleDto> Handle(UpdateWorkflowEscalationRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowEscalationRuleDto> HandleCoreAsync(UpdateWorkflowEscalationRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.EscalationRuleNotFound();
        await writer.ApplyAsync(rule, request.Fields, cancellationToken).ConfigureAwait(false);
        rules.Update(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowEscalationRuleDto>(rule);
    }
}
