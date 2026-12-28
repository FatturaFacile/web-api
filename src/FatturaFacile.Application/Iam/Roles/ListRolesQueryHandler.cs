// <copyright file="ListRolesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="ListRolesQuery"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="roles">The roles.</param>
/// <param name="store">The parts of the roles.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRolesQueryHandler(RoleAccess access, IRepository<Role> roles, RoleStore store, IMapper mapper) : IRequestHandler<ListRolesQuery, IReadOnlyList<RoleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RoleDto>> Handle(ListRolesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<RoleDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(PermissionCatalog.RolesView, cancellationToken).ConfigureAwait(false);
        var tenantId = access.GetTenantId();
        var found = await roles.ListAsync(r => r.TenantId == null || r.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var ids = found.Select(r => r.Id).ToList();
        var granted = (await store.PermissionsAsync(ids, cancellationToken).ConfigureAwait(false)).ToLookup(p => p.RoleId, p => p.Permission);
        return
        [
            .. found.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
                .Select(r => mapper.Map<RoleDto>(r) with { Permissions = r.IsSystem ? PermissionCatalog.DefaultsFor(r.Key) : [.. granted[r.Id].Order(StringComparer.Ordinal)] }),
        ];
    }
}
