// <copyright file="VerifyRfqPortalTokenQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="VerifyRfqPortalTokenQuery"/>.
/// </summary>
/// <param name="access">The portal access rule.</param>
public sealed class VerifyRfqPortalTokenQueryHandler(RfqPortalAccess access) : IRequestHandler<VerifyRfqPortalTokenQuery, Guid>
{
    /// <inheritdoc/>
    public Task<Guid> Handle(VerifyRfqPortalTokenQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Guid> HandleCoreAsync(VerifyRfqPortalTokenQuery request, CancellationToken cancellationToken)
    {
        var session = await access.OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        return session.Invitation.Id;
    }
}
