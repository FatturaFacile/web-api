// <copyright file="ReportDefinitionAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics;

/// <summary>Who sees and who changes a saved report: own or shared to read, owner or administrator to change.</summary>
/// <param name="definitions">The saved reports.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReportDefinitionAccess(
    IRepository<ReportDefinition> definitions,
    IRepository<TenantMembership> memberships,
    ICurrentUserService currentUser,
    ITenantProvider tenants,
    IMapper mapper)
{
    /// <summary>Gets the caller.</summary>
    public Guid UserId => currentUser.UserId ?? Guid.Empty;

    /// <summary>Gets a report the caller may read.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When it does not exist or is private to another user.</exception>
    public async Task<ReportDefinition> VisibleAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = await definitions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return found is not null && (found.IsShared || found.UserId == UserId) ? found : throw AnalyticsErrors.ReportNotFound();
    }

    /// <summary>Gets a report the caller may change.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">When the caller is neither the owner nor an administrator.</exception>
    public async Task<ReportDefinition> ManageableAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = await VisibleAsync(id, cancellationToken).ConfigureAwait(false);
        if (found.UserId == UserId)
        {
            return found;
        }

        var userId = UserId;
        var tenantId = tenants.TenantId;
        var rows = await memberships
            .ListAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken)
            .ConfigureAwait(false);
        return rows.Any(m => string.Equals(m.Role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(m.Role, TenantRoles.Admin, StringComparison.Ordinal)) ? found : throw AnalyticsErrors.ReportNotManageable();
    }

    /// <summary>Maps a report for the caller.</summary>
    /// <param name="definition">The report.</param>
    /// <returns>The DTO.</returns>
    public ReportDefinitionDto Map(ReportDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return mapper.Map<ReportDefinitionDto>(definition) with { IsOwner = definition.UserId == UserId };
    }
}
