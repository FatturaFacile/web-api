// <copyright file="RolePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Builds the response of one role.</summary>
/// <param name="store">The parts of the roles.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RolePresenter(RoleStore store, IMapper mapper)
{
    /// <summary>Presents a saved role.</summary>
    /// <param name="role">The role.</param>
    /// <param name="parts">The parts to include.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    public Task<RoleDto> PresentAsync(Role role, RoleParts parts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(role);
        return PresentCoreAsync(role, parts, cancellationToken);
    }

    private async Task<RoleDto> PresentCoreAsync(Role role, RoleParts parts, CancellationToken cancellationToken)
    {
        Guid[] ids = [role.Id];
        var dto = mapper.Map<RoleDto>(role);
        if (parts.HasFlag(RoleParts.Permissions))
        {
            var granted = await store.PermissionsAsync(ids, cancellationToken).ConfigureAwait(false);
            dto = dto with { Permissions = role.IsSystem ? PermissionCatalog.DefaultsFor(role.Key) : [.. granted.Select(p => p.Permission).Order(StringComparer.Ordinal)] };
        }

        if (parts.HasFlag(RoleParts.AbacRules))
        {
            dto = dto with { AbacRules = await store.RulesAsync(ids, cancellationToken).ConfigureAwait(false) };
        }

        return parts.HasFlag(RoleParts.FieldPolicies)
            ? dto with { FieldPolicies = await store.PoliciesAsync(ids, cancellationToken).ConfigureAwait(false) }
            : dto;
    }
}
