// <copyright file="VerifyCrmEndpointSubscriptionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Handles <see cref="VerifyCrmEndpointSubscriptionQuery"/>.</summary>
/// <param name="authenticator">The authenticator.</param>
public sealed class VerifyCrmEndpointSubscriptionQueryHandler(CrmIntakeAuthenticator authenticator)
    : IRequestHandler<VerifyCrmEndpointSubscriptionQuery, string>
{
    /// <inheritdoc/>
    public Task<string> Handle(VerifyCrmEndpointSubscriptionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<string> HandleCoreAsync(VerifyCrmEndpointSubscriptionQuery request, CancellationToken cancellationToken)
    {
        var endpoint = await authenticator.EndpointAsync(request.Token, cancellationToken).ConfigureAwait(false);
        return authenticator.Subscribe(endpoint, new CrmSubscriptionCheck(request.Mode, request.Challenge, request.VerifyToken));
    }
}
