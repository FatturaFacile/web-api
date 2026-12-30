// <copyright file="GetIntercompanyRunWorkflowQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyRunWorkflowQuery"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="workflows">The run workflow.</param>
public sealed class GetIntercompanyRunWorkflowQueryHandler(
    IntercompanyRunAccess access,
    IntercompanyRunWorkflows workflows)
    : IRequestHandler<GetIntercompanyRunWorkflowQuery, IntercompanyRunWorkflowDto>
{
    /// <inheritdoc />
    public Task<IntercompanyRunWorkflowDto> Handle(GetIntercompanyRunWorkflowQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyRunWorkflowDto> HandleCoreAsync(GetIntercompanyRunWorkflowQuery request, CancellationToken cancellationToken)
    {
        var (run, _) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        return await workflows.PresentAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
