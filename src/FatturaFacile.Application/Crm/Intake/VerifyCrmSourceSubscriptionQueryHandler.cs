// <copyright file="VerifyCrmSourceSubscriptionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Handles <see cref="VerifyCrmSourceSubscriptionQuery"/>.</summary>
/// <param name="authenticator">The authenticator.</param>
public sealed class VerifyCrmSourceSubscriptionQueryHandler(CrmIntakeAuthenticator authenticator)
    : IRequestHandler<VerifyCrmSourceSubscriptionQuery, string>
{
    /// <inheritdoc/>
    public Task<string> Handle(VerifyCrmSourceSubscriptionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<string> HandleCoreAsync(VerifyCrmSourceSubscriptionQuery request, CancellationToken cancellationToken)
    {
        var source = await authenticator.SourceAsync(request.SourceId, cancellationToken).ConfigureAwait(false);
        return CrmIntakeAuthenticator.Subscribe(source, new CrmSubscriptionCheck(request.Mode, request.Challenge, request.VerifyToken));
    }
}
