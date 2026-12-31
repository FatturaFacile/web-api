// <copyright file="CustomsPortalAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Customs.Portal;

/// <summary>Opens the shipments of the portal with the magic link of a customer.</summary>
/// <param name="tokens">The portal tokens.</param>
public sealed class CustomsPortalAccess(PortalTokenService tokens)
{
    private const string CustomsType = "customs";

    /// <summary>Resolves a link and binds its company.</summary>
    /// <param name="token">The secret of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The link does not open the shipments.</exception>
    public async Task<PortalAccessToken> ResolveAsync(string? token, CancellationToken cancellationToken)
    {
        var access = await tokens.ResolveTokenAsync(token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var opens = string.Equals(access.TokenType, PortalAccessToken.DashboardType, StringComparison.Ordinal)
            || string.Equals(access.TokenType, CustomsType, StringComparison.Ordinal);

        // A link limited to one record does not open the shipments.
        return opens && access.ScopeType is null ? access : throw CustomsErrors.PortalLinkForbidden();
    }
}
