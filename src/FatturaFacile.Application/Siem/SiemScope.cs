// <copyright file="SiemScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Siem;

/// <summary>The tenant and the actor of a SIEM request.</summary>
public static class SiemScope
{
    /// <summary>The active tenant.</summary>
    /// <param name="tenants">The tenant provider.</param>
    /// <returns>The identifier.</returns>
    /// <exception cref="ForbiddenAccessException">No company is active.</exception>
    public static Guid Tenant(ITenantProvider tenants)
    {
        ArgumentNullException.ThrowIfNull(tenants);
        return tenants.TenantId ?? throw new ForbiddenAccessException("tenant_context_required", "An active company is required.");
    }

    /// <summary>The signed-in user.</summary>
    /// <param name="currentUser">The current user.</param>
    /// <returns>The identifier.</returns>
    /// <exception cref="UnauthenticatedException">Nobody is signed in.</exception>
    public static Guid Actor(ICurrentUserService currentUser)
    {
        ArgumentNullException.ThrowIfNull(currentUser);
        return currentUser.UserId ?? throw new UnauthenticatedException();
    }
}
