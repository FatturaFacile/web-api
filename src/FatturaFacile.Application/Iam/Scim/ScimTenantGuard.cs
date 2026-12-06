// <copyright file="ScimTenantGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Reads the tenant a SCIM request was authenticated for.
/// </summary>
public static class ScimTenantGuard
{
    /// <summary>
    /// Returns the tenant of the request.
    /// </summary>
    /// <param name="tenantProvider">The tenant context.</param>
    /// <returns>The tenant identifier.</returns>
    /// <exception cref="UnauthenticatedException">The request carries no tenant.</exception>
    public static Guid Require(ITenantProvider tenantProvider)
    {
        ArgumentNullException.ThrowIfNull(tenantProvider);
        return tenantProvider.TenantId ?? throw new UnauthenticatedException();
    }
}
