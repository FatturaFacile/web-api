// <copyright file="GetTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="GetTemplateQuery"/>.</summary>
/// <param name="templates">The template rules.</param>
public sealed class GetTemplateQueryHandler(CommunicationTemplates templates) : IRequestHandler<GetTemplateQuery, CommunicationTemplateDto>
{
    /// <inheritdoc/>
    public Task<CommunicationTemplateDto> Handle(GetTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CommunicationTemplateDto> HandleCoreAsync(GetTemplateQuery request, CancellationToken cancellationToken) =>
        templates.Present(await templates.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
