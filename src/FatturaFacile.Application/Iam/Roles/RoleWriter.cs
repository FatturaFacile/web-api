// <copyright file="RoleWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>
/// The writes shared by the role commands: finding, creating, guarding and auditing roles.
/// </summary>
/// <param name="roles">The roles.</param>
/// <param name="store">The parts of the roles.</param>
/// <param name="access">The caller.</param>
/// <param name="audit">The security audit.</param>
public sealed class RoleWriter(IRepository<Role> roles, RoleStore store, RoleAccess access, ISecurityAuditWriter audit)
{
    /// <summary>Refuses undeclared permissions and permissions the acting user does not hold.</summary>
    /// <param name="permissions">The permissions to grant.</param>
    /// <param name="held">What the acting user holds.</param>
    /// <exception cref="ConflictException">A permission is not declared.</exception>
    /// <exception cref="ForbiddenAccessException">The acting user lacks a permission.</exception>
    public static void EnsureGrantable(IEnumerable<string> permissions, EffectiveAccess held)
    {
        ArgumentNullException.ThrowIfNull(permissions);
        ArgumentNullException.ThrowIfNull(held);
        foreach (var permission in permissions)
        {
            if (!PermissionCatalog.IsKnown(permission))
            {
                throw RoleErrors.UnknownPermission(permission);
            }

            if (!PermissionCatalog.Grants(held.Permissions, permission))
            {
                throw RoleErrors.Escalation($"You cannot grant the permission [{permission}].");
            }
        }
    }

    /// <summary>Finds a role of the company or a built-in one.</summary>
    /// <param name="id">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored role.</returns>
    /// <exception cref="EntityNotFoundException">No such role.</exception>
    public async Task<Role> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = access.GetTenantId();
        var found = await roles.ListAsync(r => r.Id == id && (r.TenantId == null || r.TenantId == tenantId), cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found[0] : throw EntityNotFoundException.For(nameof(Role), id);
    }

    /// <summary>Finds a custom role of the company.</summary>
    /// <param name="id">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The custom role.</returns>
    /// <exception cref="ConflictException">The role is built in.</exception>
    public async Task<Role> FindEditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var role = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        return role.IsSystem || role.TenantId is null ? throw RoleErrors.SystemRoleReadOnly() : role;
    }

    /// <summary>Adds a custom role with a key unique in the company; the caller saves.</summary>
    /// <param name="name">The name.</param>
    /// <param name="description">The description.</param>
    /// <param name="permissions">The permissions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new role.</returns>
    public Task<Role> AddAsync(string name, string? description, IReadOnlyCollection<string> permissions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(name);
        return AddCoreAsync(name, description, permissions, cancellationToken);
    }

    /// <summary>Marks a role changed, so that its entity tag moves.</summary>
    /// <param name="role">The role.</param>
    public void Touch(Role role) => roles.Update(role);

    /// <summary>Removes a role.</summary>
    /// <param name="role">The role.</param>
    public void Remove(Role role) => roles.Remove(role);

    /// <summary>Records a security event of role management.</summary>
    /// <param name="eventType">The event.</param>
    /// <param name="reason">What changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AuditAsync(string eventType, string reason, CancellationToken cancellationToken) =>
        audit.RecordAsync(new SecurityAuditRecord { EventType = eventType, Reason = reason }, cancellationToken);

    private static string Slug(string name)
    {
        var builder = new StringBuilder();
        foreach (var c in name.Trim().Normalize(NormalizationForm.FormD))
        {
            if (char.IsAsciiLetterOrDigit(c))
            {
                _ = builder.Append(char.ToLowerInvariant(c));
            }
            else if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && builder.Length > 0 && builder[^1] != '_')
            {
                _ = builder.Append('_');
            }
        }

        var slug = builder.ToString().Trim('_');
        return slug.Length == 0 ? "role" : slug[..Math.Min(slug.Length, 90)];
    }

    private async Task<Role> AddCoreAsync(string name, string? description, IReadOnlyCollection<string> permissions, CancellationToken cancellationToken)
    {
        var tenantId = access.GetTenantId();
        var existing = await roles.ListAsync(r => r.TenantId == null || r.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var taken = existing.Select(r => r.Key).ToHashSet(StringComparer.Ordinal);
        var slug = Slug(name);
        var key = Enumerable.Range(1, taken.Count + 1)
            .Select(i => i == 1 ? slug : slug + "_" + i.ToString(CultureInfo.InvariantCulture))
            .First(candidate => !taken.Contains(candidate));

        var role = new Role(key, name);
        role.Describe(name, description);
        role.AssignTenant(tenantId);
        await roles.AddAsync(role, cancellationToken).ConfigureAwait(false);
        await store.ReplacePermissionsAsync(role, permissions, cancellationToken).ConfigureAwait(false);
        return role;
    }
}
