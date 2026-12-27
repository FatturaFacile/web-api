// <copyright file="RoleStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>
/// Reads and replaces the permissions, attribute-based rules and field policies of roles.
/// </summary>
/// <param name="permissions">The permissions.</param>
/// <param name="rules">The attribute-based rules.</param>
/// <param name="policies">The field policies.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RoleStore(
    IRepository<RolePermission> permissions,
    IRepository<RoleAbacRule> rules,
    IRepository<RoleFieldPolicy> policies,
    IMapper mapper)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /// <summary>Reads the permissions of roles.</summary>
    /// <param name="roleIds">The roles.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The permissions.</returns>
    public Task<IReadOnlyList<RolePermission>> PermissionsAsync(IReadOnlyCollection<Guid> roleIds, CancellationToken cancellationToken) =>
        permissions.ListAsync(p => roleIds.Contains(p.RoleId), cancellationToken);

    /// <summary>Reads the attribute-based rules of roles.</summary>
    /// <param name="roleIds">The roles.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    public async Task<IReadOnlyList<RoleAbacRuleDto>> RulesAsync(IReadOnlyCollection<Guid> roleIds, CancellationToken cancellationToken)
    {
        var rows = await rules.ListAsync(r => roleIds.Contains(r.RoleId), cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(r => r.Id).Select(r => new RoleAbacRuleDto(r.Permission, r.Effect, JsonSerializer.Deserialize<List<AbacConditionDto>>(r.ConditionsJson, Json) ?? []))];
    }

    /// <summary>Reads the field policies of roles.</summary>
    /// <param name="roleIds">The roles.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policies.</returns>
    public async Task<IReadOnlyList<RoleFieldPolicyDto>> PoliciesAsync(IReadOnlyCollection<Guid> roleIds, CancellationToken cancellationToken)
    {
        var rows = await policies.ListAsync(p => roleIds.Contains(p.RoleId), cancellationToken).ConfigureAwait(false);
        return mapper.Map<List<RoleFieldPolicyDto>>(rows.OrderBy(p => p.Resource, StringComparer.Ordinal).ThenBy(p => p.Field, StringComparer.Ordinal).ToList());
    }

    /// <summary>Replaces the permissions of a custom role; the caller saves.</summary>
    /// <param name="role">The role.</param>
    /// <param name="keys">The new permissions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReplacePermissionsAsync(Role role, IEnumerable<string> keys, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(role);
        ArgumentNullException.ThrowIfNull(keys);
        return ReplacePermissionsCoreAsync(role, keys, cancellationToken);
    }

    /// <summary>Replaces the attribute-based rules of a custom role; the caller saves.</summary>
    /// <param name="role">The role.</param>
    /// <param name="items">The new rules.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReplaceRulesAsync(Role role, IEnumerable<RoleAbacRuleDto> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(role);
        ArgumentNullException.ThrowIfNull(items);
        return ReplaceRulesCoreAsync(role, items, cancellationToken);
    }

    /// <summary>Replaces the field policies of a custom role; the caller saves.</summary>
    /// <param name="role">The role.</param>
    /// <param name="items">The new policies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReplacePoliciesAsync(Role role, IEnumerable<RoleFieldPolicyDto> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(role);
        ArgumentNullException.ThrowIfNull(items);
        return ReplacePoliciesCoreAsync(role, items, cancellationToken);
    }

    private async Task ReplacePermissionsCoreAsync(Role role, IEnumerable<string> keys, CancellationToken cancellationToken)
    {
        foreach (var old in await permissions.ListAsync(p => p.RoleId == role.Id, cancellationToken).ConfigureAwait(false))
        {
            permissions.Remove(old);
        }

        foreach (var key in keys.Distinct(StringComparer.Ordinal))
        {
            var row = new RolePermission(role.Id, key);
            row.AssignTenant(role.TenantId);
            await permissions.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task ReplaceRulesCoreAsync(Role role, IEnumerable<RoleAbacRuleDto> items, CancellationToken cancellationToken)
    {
        foreach (var old in await rules.ListAsync(r => r.RoleId == role.Id, cancellationToken).ConfigureAwait(false))
        {
            rules.Remove(old);
        }

        foreach (var item in items)
        {
            var row = new RoleAbacRule(role.Id, item.Permission, item.Effect, JsonSerializer.Serialize(item.Conditions, Json));
            row.AssignTenant(role.TenantId);
            await rules.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task ReplacePoliciesCoreAsync(Role role, IEnumerable<RoleFieldPolicyDto> items, CancellationToken cancellationToken)
    {
        foreach (var old in await policies.ListAsync(p => p.RoleId == role.Id, cancellationToken).ConfigureAwait(false))
        {
            policies.Remove(old);
        }

        foreach (var item in items)
        {
            var row = new RoleFieldPolicy(role.Id, item.Resource, item.Field, item.Visibility, item.Kind);
            row.AssignTenant(role.TenantId);
            await policies.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
    }
}
