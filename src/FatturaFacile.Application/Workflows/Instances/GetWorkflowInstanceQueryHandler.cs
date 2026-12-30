// <copyright file="GetWorkflowInstanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Reads one instance.</summary>
/// <param name="visibility">The visibility rules.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetWorkflowInstanceQueryHandler(WorkflowVisibility visibility, WorkflowInstancePresenter presenter)
    : IRequestHandler<GetWorkflowInstanceQuery, WorkflowInstanceDto>
{
    /// <inheritdoc/>
    public Task<WorkflowInstanceDto> Handle(GetWorkflowInstanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowInstanceDto> HandleCoreAsync(GetWorkflowInstanceQuery request, CancellationToken cancellationToken)
    {
        var instance = await visibility.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.ReadAsync(instance, cancellationToken).ConfigureAwait(false);
    }
}
