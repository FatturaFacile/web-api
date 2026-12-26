// <copyright file="GetWorkflowRemoteApprovalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>Handles <see cref="GetWorkflowRemoteApprovalQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="steps">The steps.</param>
/// <param name="instances">The instances.</param>
/// <param name="people">The members.</param>
/// <param name="subjects">The documents.</param>
public sealed class GetWorkflowRemoteApprovalQueryHandler(
    WorkflowRemoteApprovalGate gate,
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowInstance> instances,
    IWorkflowPeopleDirectory people,
    IWorkflowSubjectDirectory subjects)
    : IRequestHandler<GetWorkflowRemoteApprovalQuery, WorkflowRemoteApprovalDto>
{
    /// <inheritdoc/>
    public Task<WorkflowRemoteApprovalDto> Handle(GetWorkflowRemoteApprovalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowRemoteApprovalDto> HandleCoreAsync(GetWorkflowRemoteApprovalQuery request, CancellationToken cancellationToken)
    {
        var token = await gate.OpenAsync(request.Token, request.Action, cancellationToken).ConfigureAwait(false);
        var step = await steps.GetByIdAsync(token.WorkflowInstanceStepId, cancellationToken).ConfigureAwait(false)
            ?? throw WorkflowErrors.LinkInvalid();
        var instance = await instances.GetByIdAsync(step.WorkflowInstanceId, cancellationToken).ConfigureAwait(false)
            ?? throw WorkflowErrors.LinkInvalid();
        WorkflowSubjectFacts? facts = null;
        if (subjects.Handles(instance.ApprovableType))
        {
            var found = await subjects.LookupAsync(instance.ApprovableType, [instance.ApprovableId], cancellationToken).ConfigureAwait(false);
            facts = found.GetValueOrDefault(instance.ApprovableId);
        }

        var names = await people.NamesAsync([instance.InitiatorUserId, token.AuthorizedUserId], cancellationToken).ConfigureAwait(false);
        return new WorkflowRemoteApprovalDto
        {
            RequiresReauth = token.RequiresReauth,
            SubjectLabel = facts?.Label,
            SubjectType = instance.ApprovableType,
            Amount = token.Amount,
            Currency = facts?.Currency,
            RequesterName = names.GetValueOrDefault(instance.InitiatorUserId),
            ApproverName = names.GetValueOrDefault(token.AuthorizedUserId),
            Action = token.ActionType,
            ExpiresAt = token.ExpiresAt,
        };
    }
}
