// <copyright file="GetProfileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Session;

/// <summary>
/// Handles <see cref="GetProfileQuery"/>: the account data, the tenants of the caller and the active tenant (the tenant
/// of the request, else the preferred tenant, else the first membership).
/// </summary>
/// <param name="currentUser">The caller.</param>
/// <param name="users">The identity store.</param>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenant of the request.</param>
public sealed class GetProfileQueryHandler(
    ICurrentUserService currentUser,
    IUserDirectory users,
    IRepository<TenantMembership> memberships,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider) : IRequestHandler<GetProfileQuery, ProfileDto>
{
    /// <inheritdoc/>
    public async Task<ProfileDto> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var user = await users.FindAsync(userId, cancellationToken).ConfigureAwait(false) ?? throw new UnauthenticatedException();

        var active = await memberships.ListAsync(m => m.UserId == userId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        var tenantIds = active.Select(m => m.TenantId).ToList();
        var tenantRows = await tenants.ListAsync(t => tenantIds.Contains(t.Id), cancellationToken).ConfigureAwait(false);
        var byId = tenantRows.ToDictionary(t => t.Id);

        var tenantList = active
            .Where(m => byId.ContainsKey(m.TenantId))
            .OrderBy(m => m.CreatedAt)
            .ThenBy(m => m.Id)
            .Select(m => new TenantMembershipDto { Id = m.TenantId, Name = byId[m.TenantId].Name, Role = m.Role, Permissions = m.Permissions })
            .ToList();

        var activeMembership = SelectActive(active, byId, tenantProvider.TenantId, user.PreferredTenantId);
        var activeTenant = activeMembership is null
            ? null
            : new ActiveTenantDto
            {
                Id = activeMembership.TenantId,
                Name = byId[activeMembership.TenantId].Name,
                Country = byId[activeMembership.TenantId].Country,
                Role = activeMembership.Role,
            };

        return new ProfileDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Phone = user.Phone,
            Locale = user.Locale,
            IsActive = user.IsActive,
            IsPlatformAdmin = user.IsPlatformAdmin,
            Permissions = activeMembership?.Permissions ?? [],
            ActiveTenant = activeTenant,
            Tenants = tenantList.AsReadOnly(),
        };
    }

    private static TenantMembership? SelectActive(
        IReadOnlyList<TenantMembership> active,
        Dictionary<Guid, Tenant> tenantsById,
        Guid? requestTenantId,
        Guid? preferredTenantId)
    {
        var known = active.Where(m => tenantsById.ContainsKey(m.TenantId)).OrderBy(m => m.CreatedAt).ThenBy(m => m.Id).ToList();
        return known.Find(m => m.TenantId == requestTenantId)
            ?? known.Find(m => m.TenantId == preferredTenantId)
            ?? known.FirstOrDefault();
    }
}
