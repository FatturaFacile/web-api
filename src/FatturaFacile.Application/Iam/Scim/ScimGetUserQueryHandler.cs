// <copyright file="ScimGetUserQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimGetUserQuery"/>.
/// </summary>
/// <param name="directory">The user directory.</param>
/// <param name="tenantProvider">The tenant context.</param>
public sealed class ScimGetUserQueryHandler(IScimUserDirectory directory, ITenantProvider tenantProvider) : IRequestHandler<ScimGetUserQuery, ScimUserResource>
{
    /// <inheritdoc/>
    public Task<ScimUserResource> Handle(ScimGetUserQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ScimUserResource> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = ScimTenantGuard.Require(tenantProvider);
        return await directory.FindAsync(tenantId, id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("User", id);
    }
}
