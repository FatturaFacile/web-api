// <copyright file="GetOmniTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="GetOmniTemplateQuery"/>.</summary>
/// <param name="rules">The template rules.</param>
public sealed class GetOmniTemplateQueryHandler(OmniTemplates rules)
    : IRequestHandler<GetOmniTemplateQuery, OmniTemplateDto>
{
    /// <inheritdoc/>
    public Task<OmniTemplateDto> Handle(GetOmniTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniTemplateDto> HandleCoreAsync(GetOmniTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return (await rules.PresentAsync([template], cancellationToken).ConfigureAwait(false))[0];
    }
}
