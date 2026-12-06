// <copyright file="ListTenantUsersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.TenantUsers;

/// <summary>
/// Handles <see cref="ListTenantUsersQuery"/>.
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="modules">The module catalogue repository.</param>
/// <param name="directory">The account directory.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class ListTenantUsersQueryHandler(
    IRepository<TenantMembership> memberships,
    IRepository<ModulePermission> modules,
    IMemberDirectory directory,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock) : IRequestHandler<ListTenantUsersQuery, IReadOnlyList<TenantMemberDto>>
{
    /// <summary>
    /// The level of a module a member is denied.
    /// </summary>
    public const string LevelBlocked = "blocked";

    /// <summary>
    /// The level of a module a member can read.
    /// </summary>
    public const string LevelRead = "read";

    /// <summary>
    /// The level of a module a member can change.
    /// </summary>
    public const string LevelWrite = "write";

    /// <inheritdoc/>
    public Task<IReadOnlyList<TenantMemberDto>> Handle(ListTenantUsersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static Dictionary<string, string> LevelsOf(IReadOnlyList<string> permissions, IReadOnlyList<string> moduleKeys)
    {
        Dictionary<string, string> levels = [with(StringComparer.Ordinal)];
        foreach (var module in moduleKeys)
        {
            var level = LevelOf(permissions, module);
            if (level is not null)
            {
                levels[module] = level;
            }
        }

        return levels;
    }

    private static string? LevelOf(IReadOnlyList<string> permissions, string module)
    {
        if (permissions.Contains("deny:" + module, StringComparer.Ordinal))
        {
            return LevelBlocked;
        }

        if (permissions.Contains(module + ".write", StringComparer.Ordinal))
        {
            return LevelWrite;
        }

        var readOnly = permissions.Contains("deny:" + module + ".write", StringComparer.Ordinal)
            || permissions.Contains(module + ".read", StringComparer.Ordinal);
        return readOnly ? LevelRead : null;
    }

    private async Task<IReadOnlyList<TenantMemberDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? Guid.Empty;
        var rows = await memberships.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var accounts = await directory.ListAsync([.. rows.Select(m => m.UserId).Distinct()], cancellationToken).ConfigureAwait(false);
        var catalogue = await modules.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var moduleKeys = catalogue.Select(m => m.Module).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
        var membershipByUser = rows.GroupBy(m => m.UserId).ToDictionary(g => g.Key, g => g.First());
        var now = clock.UtcNow;

        return
        [
            .. accounts
                .Where(a => membershipByUser.ContainsKey(a.Id))
                .OrderBy(a => a.Name, StringComparer.CurrentCultureIgnoreCase)
                .Select(account =>
                {
                    var membership = membershipByUser[account.Id];
                    var locked = account.LockedUntil > now;
                    return new TenantMemberDto
                    {
                        Id = account.Id,
                        Name = account.Name,
                        Email = account.Email,
                        IsActive = account.IsActive,
                        Locked = locked,
                        LockedUntil = locked ? account.LockedUntil : null,
                        FailedAttempts = account.FailedAttempts,
                        Role = membership.Role,
                        Suspended = membership.IsSuspended,
                        Permissions = membership.Permissions,
                        Modules = LevelsOf(membership.Permissions, moduleKeys),
                        CreatedAt = account.CreatedAt,
                    };
                }),
        ];
    }
}
