// <copyright file="DesignedReportAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Who sees and who changes a designed report.</summary>
/// <param name="reports">The reports.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DesignedReportAccess(
    IRepository<DesignedReport> reports,
    IRepository<TenantMembership> memberships,
    ICurrentUserService currentUser,
    ITenantProvider tenants,
    IMapper mapper)
{
    /// <summary>Gets the caller.</summary>
    public Guid UserId => currentUser.UserId ?? Guid.Empty;

    /// <summary>The reports the caller sees.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public async Task<IQueryable<DesignedReport>> VisibleAsync(CancellationToken cancellationToken)
    {
        var userId = UserId;
        var me = userId.ToString("D");
        var role = await RoleAsync(cancellationToken).ConfigureAwait(false);
        var quotedRole = $"\"{role}\"";
        var hasRole = role is not null;
        var visibility = hasRole ? ReportVisibilities.RoleShared : string.Empty;
#pragma warning disable S1067 // One database predicate: splitting it would change the query.
        Expression<Func<DesignedReport, bool>> visible = d => d.IsShared
            || d.UserId == userId
            || d.SharedWithJson.Contains(me)
            || (d.Visibility == visibility && d.SharedRoleIdsJson.Contains(quotedRole));
#pragma warning restore S1067
        return reports.Query().Where(visible);
    }

    /// <summary>Gets a report the caller may read.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When it does not exist or is private to another user.</exception>
    public async Task<DesignedReport> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = await reports.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticsErrors.DesignedReportNotFound();
        if (found.IsShared || found.UserId == UserId || Users(found).Contains(UserId))
        {
            return found;
        }

        var role = string.Equals(found.Visibility, ReportVisibilities.RoleShared, StringComparison.Ordinal)
            ? await RoleAsync(cancellationToken).ConfigureAwait(false)
            : null;
        return role is not null && Roles(found).Contains(role, StringComparer.Ordinal) ? found : throw AnalyticsErrors.DesignedReportNotFound();
    }

    /// <summary>Gets a report the caller may change.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">When the caller is neither the owner nor an administrator.</exception>
    public async Task<DesignedReport> ManageableAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        if (found.UserId == UserId)
        {
            return found;
        }

        var role = await RoleAsync(cancellationToken).ConfigureAwait(false);
        return string.Equals(role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(role, TenantRoles.Admin, StringComparison.Ordinal) ? found : throw AnalyticsErrors.DesignedReportNotManageable();
    }

    /// <summary>Whether every user is an active member of the company.</summary>
    /// <param name="users">The users.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when all of them are.</returns>
    public Task<bool> AreMembersAsync(IReadOnlyList<Guid> users, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(users);
        return users.Count == 0 ? Task.FromResult(true) : MembersAsync([.. users], cancellationToken);
    }

    /// <summary>Maps a report for the caller.</summary>
    /// <param name="report">The report.</param>
    /// <returns>The DTO.</returns>
    public DesignedReportDto Map(DesignedReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var own = report.UserId == UserId;
        return mapper.Map<DesignedReportDto>(report) with { IsOwner = own, SharedWith = own ? Users(report) : [] };
    }

    private static IReadOnlyList<Guid> Users(DesignedReport report) => JsonSerializer.Deserialize<Guid[]>(report.SharedWithJson) ?? [];

    private static IReadOnlyList<string> Roles(DesignedReport report) => JsonSerializer.Deserialize<string[]>(report.SharedRoleIdsJson) ?? [];

    private async Task<bool> MembersAsync(List<Guid> wanted, CancellationToken cancellationToken)
    {
        var tenantId = tenants.TenantId;
        var found = await memberships
            .ListAsync(m => m.TenantId == tenantId && wanted.Contains(m.UserId) && m.SuspendedAt == null, cancellationToken)
            .ConfigureAwait(false);
        var members = found.Select(m => m.UserId).ToHashSet();
        return wanted.TrueForAll(members.Contains);
    }

    private async Task<string?> RoleAsync(CancellationToken cancellationToken)
    {
        var userId = UserId;
        var tenantId = tenants.TenantId;
        var rows = await memberships
            .ListAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken)
            .ConfigureAwait(false);
        return rows.Count > 0 ? rows[0].Role : null;
    }
}
