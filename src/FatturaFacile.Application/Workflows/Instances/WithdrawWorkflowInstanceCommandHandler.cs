// <copyright file="WithdrawWorkflowInstanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Engine;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Withdraws an instance.</summary>
/// <param name="closer">The closer.</param>
/// <param name="caller">The caller.</param>
/// <param name="clock">The clock.</param>
public sealed class WithdrawWorkflowInstanceCommandHandler(WorkflowInstanceCloser closer, WorkflowCaller caller, IDateTimeProvider clock)
    : IRequestHandler<WithdrawWorkflowInstanceCommand, WorkflowInstanceActionDto>
{
    /// <inheritdoc/>
    public Task<WorkflowInstanceActionDto> Handle(WithdrawWorkflowInstanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowInstanceActionDto> HandleCoreAsync(WithdrawWorkflowInstanceCommand request, CancellationToken cancellationToken)
    {
        var instance = await closer.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (instance.InitiatorUserId != caller.UserId)
        {
            throw WorkflowErrors.InstanceForbidden();
        }

        var result = await closer.CloseAsync(instance, WorkflowAuditEvents.Withdrawn, reason: null, cancellationToken).ConfigureAwait(false);
        instance.WithdrawnAt = clock.UtcNow;
        return result;
    }
}
