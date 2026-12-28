// <copyright file="CancelWorkflowInstanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Engine;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Cancels an instance.</summary>
/// <param name="closer">The closer.</param>
/// <param name="caller">The caller.</param>
public sealed class CancelWorkflowInstanceCommandHandler(WorkflowInstanceCloser closer, WorkflowCaller caller)
    : IRequestHandler<CancelWorkflowInstanceCommand, WorkflowInstanceActionDto>
{
    /// <inheritdoc/>
    public Task<WorkflowInstanceActionDto> Handle(CancelWorkflowInstanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowInstanceActionDto> HandleCoreAsync(CancelWorkflowInstanceCommand request, CancellationToken cancellationToken)
    {
        var instance = await closer.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
        if (instance.InitiatorUserId != caller.UserId)
        {
            if (!await caller.IsDesignerAsync(cancellationToken).ConfigureAwait(false))
            {
                throw WorkflowErrors.InstanceForbidden();
            }

            if (reason is null)
            {
                throw WorkflowErrors.CancelReasonRequired();
            }
        }

        return await closer.CloseAsync(instance, WorkflowAuditEvents.Cancelled, reason, cancellationToken).ConfigureAwait(false);
    }
}
