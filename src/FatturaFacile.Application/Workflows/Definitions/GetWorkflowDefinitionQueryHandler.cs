// <copyright file="GetWorkflowDefinitionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Handles <see cref="GetWorkflowDefinitionQuery"/>.</summary>
/// <param name="reader">The definitions.</param>
public sealed class GetWorkflowDefinitionQueryHandler(WorkflowDefinitionReader reader)
    : IRequestHandler<GetWorkflowDefinitionQuery, WorkflowDefinitionDto>
{
    /// <inheritdoc/>
    public Task<WorkflowDefinitionDto> Handle(GetWorkflowDefinitionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowDefinitionDto> HandleCoreAsync(GetWorkflowDefinitionQuery request, CancellationToken cancellationToken)
    {
        var definition = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(definition, cancellationToken).ConfigureAwait(false);
    }
}
