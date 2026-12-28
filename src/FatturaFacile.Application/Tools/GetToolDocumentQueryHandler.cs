// <copyright file="GetToolDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools;

/// <summary>Handles <see cref="GetToolDocumentQuery"/>.</summary>
/// <param name="rules">The draft rules.</param>
public sealed class GetToolDocumentQueryHandler(ToolDocuments rules) : IRequestHandler<GetToolDocumentQuery, ToolDocumentDto>
{
    /// <inheritdoc/>
    public Task<ToolDocumentDto> Handle(GetToolDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ToolDocumentDto> HandleCoreAsync(GetToolDocumentQuery request, CancellationToken cancellationToken) =>
        rules.Present(await rules.RequireAsync(request.Tool, request.Id, cancellationToken).ConfigureAwait(false));
}
