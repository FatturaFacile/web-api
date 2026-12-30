// <copyright file="GetOmniThreadQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="GetOmniThreadQuery"/>.</summary>
/// <param name="rules">The conversation rules.</param>
public sealed class GetOmniThreadQueryHandler(OmniThreads rules)
    : IRequestHandler<GetOmniThreadQuery, OmniThreadDto>
{
    /// <inheritdoc/>
    public Task<OmniThreadDto> Handle(GetOmniThreadQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniThreadDto> HandleCoreAsync(GetOmniThreadQuery request, CancellationToken cancellationToken)
    {
        var thread = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return (await rules.PresentAsync([thread], cancellationToken).ConfigureAwait(false))[0];
    }
}
