// <copyright file="AuthenticateScimTokenCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="AuthenticateScimTokenCommand"/>. The token is looked up across tenants (it is what tells the
/// tenant), only by its hash. A token of an organization that is not active is recognised but not used.
/// </summary>
/// <param name="lookup">The cross-tenant token reader.</param>
/// <param name="tokens">The token repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AuthenticateScimTokenCommandHandler(
    ICrossTenantReader<ScimToken> lookup,
    IRepository<ScimToken> tokens,
    IRepository<Tenant> tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<AuthenticateScimTokenCommand, ScimPrincipal?>
{
    /// <inheritdoc/>
    public Task<ScimPrincipal?> Handle(AuthenticateScimTokenCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return string.IsNullOrWhiteSpace(request.Token)
            ? Task.FromResult<ScimPrincipal?>(null)
            : HandleCoreAsync(request.Token, cancellationToken);
    }

    private async Task<ScimPrincipal?> HandleCoreAsync(string token, CancellationToken cancellationToken)
    {
        var hash = OpaqueToken.Hash(token.Trim());
        var now = clock.UtcNow;
        var rows = await lookup.ListAsync(t => t.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        var found = rows.Count > 0 ? rows[0] : null;
        if (found?.IsActive(now) != true || found.TenantId is not { } tenantId)
        {
            return null;
        }

        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        if (tenant?.IsAccessible != true)
        {
            return new ScimPrincipal(found.Id, tenantId, IsTenantActive: false);
        }

        found.Touch(now);
        tokens.Update(found);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ScimPrincipal(found.Id, tenantId, IsTenantActive: true);
    }
}
