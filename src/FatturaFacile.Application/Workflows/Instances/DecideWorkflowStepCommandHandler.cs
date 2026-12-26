// <copyright file="DecideWorkflowStepCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Engine;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Records the decision of the signed-in member.</summary>
/// <param name="caller">The caller.</param>
/// <param name="recorder">The decisions.</param>
/// <param name="presenter">The presenter.</param>
public sealed class DecideWorkflowStepCommandHandler(
    WorkflowCaller caller,
    WorkflowDecisionRecorder recorder,
    WorkflowInstancePresenter presenter)
    : IRequestHandler<DecideWorkflowStepCommand, WorkflowInstanceStepDto>
{
    /// <inheritdoc/>
    public Task<WorkflowInstanceStepDto> Handle(DecideWorkflowStepCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowInstanceStepDto> HandleCoreAsync(DecideWorkflowStepCommand request, CancellationToken cancellationToken)
    {
        var input = new WorkflowDecisionInput(
            request.StepId,
            caller.UserId,
            WorkflowDecisionSpellings.Canonical(request.Decision.Value!),
            string.IsNullOrWhiteSpace(request.Comment.Value) ? null : request.Comment.Value.Trim())
        {
            ReassignToUserId = request.ReassignToUserId.Value,
            SignaturePayloadJson = request.SignaturePayloadJson.Value,
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent,
        };
        var step = await recorder.RecordAsync(input, cancellationToken).ConfigureAwait(false);
        return (await presenter.StepsAsync([step], cancellationToken).ConfigureAwait(false))[0];
    }
}
