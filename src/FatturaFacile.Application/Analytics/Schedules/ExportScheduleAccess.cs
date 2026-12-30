// <copyright file="ExportScheduleAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Analytics.Designer;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>A user works with their own schedules and runs; owners and administrators of the company with all of them.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="reports">The report access.</param>
/// <param name="tenants">The tenant.</param>
public sealed class ExportScheduleAccess(
    IRepository<ExportSchedule> schedules,
    IRepository<TenantMembership> memberships,
    DesignedReportAccess reports,
    ITenantProvider tenants)
{
    /// <summary>Gets the caller.</summary>
    public Guid UserId => reports.UserId;

    /// <summary>Whether the caller sees what belongs to the others.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for owners and administrators.</returns>
    public async Task<bool> IsAdministratorAsync(CancellationToken cancellationToken)
    {
        var userId = UserId;
        var tenantId = tenants.TenantId;
        var rows = await memberships
            .ListAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken)
            .ConfigureAwait(false);
        return rows.Any(m => string.Equals(m.Role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(m.Role, TenantRoles.Admin, StringComparison.Ordinal));
    }

    /// <summary>A schedule of the caller.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The schedule; "not found" when the caller does not see it.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The schedule does not exist or is not visible.</exception>
    public async Task<ExportSchedule> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = await schedules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticsErrors.ScheduleNotFound();
        return found.UserId == UserId || await IsAdministratorAsync(cancellationToken).ConfigureAwait(false)
            ? found
            : throw AnalyticsErrors.ScheduleNotFound();
    }
}
