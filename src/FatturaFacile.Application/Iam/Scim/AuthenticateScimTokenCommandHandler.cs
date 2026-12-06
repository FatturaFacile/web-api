// <copyright file="AuthenticateScimTokenCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="AuthenticateScimTokenCommand"/>. The token is looked up across tenants (it is what tells the
/// tenant), only by its hash.
/// </summary>
/// <param name="tokens">The token repository.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AuthenticateScimTokenCommandHandler(
    IRepository<ScimToken> tokens,
    ITenantProvider tenantProvider,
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
        using (tenantProvider.BeginGlobalScope())
        {
            var rows = await tokens.ListAsync(t => t.TokenHash == hash, cancellationToken).ConfigureAwait(false);
            var found = rows.FirstOrDefault();
            if (found?.IsActive(now) != true || found.TenantId is not { } tenantId)
            {
                return null;
            }

            found.Touch(now);
            tokens.Update(found);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return new ScimPrincipal(found.Id, tenantId);
        }
    }
}
