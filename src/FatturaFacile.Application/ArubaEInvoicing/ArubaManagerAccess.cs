// <copyright file="ArubaManagerAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The connection to Aruba is managed by the owners and administrators of the company, as the channel of the SDI is.</summary>
/// <param name="tenants">The companies.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenantProvider">The company of the request.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ArubaManagerAccess(
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser)
{
    /// <summary>Reads the tracked company after checking the role of the current user.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user is neither owner nor administrator.</exception>
    public Task<Tenant> RequireAsync(CancellationToken cancellationToken) =>
        SdiChannelManagers.RequireTenantAsync(tenants, memberships, tenantProvider, currentUser, cancellationToken);
}
