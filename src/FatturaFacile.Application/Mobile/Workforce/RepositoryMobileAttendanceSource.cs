// <copyright file="RepositoryMobileAttendanceSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// The attendance of the bootstrap payload, read from the work sites and the shifts of the company (Laravel
/// "GetMobileBootstrapPayloadQuery"). The clock-in records (time entries) are not migrated yet, so there is never an open entry.
/// </summary>
/// <param name="sites">The work sites.</param>
/// <param name="shifts">The shifts.</param>
/// <param name="clock">The clock.</param>
public sealed class RepositoryMobileAttendanceSource(IRepository<WorkSite> sites, IRepository<EmployeeShift> shifts, IDateTimeProvider clock) : IMobileAttendanceSource
{
    private const int UpcomingDays = 7;

    private const int UpcomingLimit = 14;

    /// <inheritdoc/>
    public async Task<MobileAttendance> ReadAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var horizon = now.AddDays(UpcomingDays);
        var active = await sites.ListAsync(s => s.IsActive, cancellationToken).ConfigureAwait(false);
        var upcoming = await shifts.ListAsync(s => s.UserId == userId && s.EndsAt >= now && s.StartsAt <= horizon, cancellationToken).ConfigureAwait(false);
        return new MobileAttendance(
            OpenEntry: null,
            WorkSites: [.. active.OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(s => s.Id).Select(SiteFields)],
            UpcomingShifts: [.. upcoming.OrderBy(s => s.StartsAt).ThenBy(s => s.Id).Take(UpcomingLimit).Select(ShiftFields)]);
    }

    private static Dictionary<string, object?> SiteFields(WorkSite site) => new(StringComparer.Ordinal)
    {
        ["id"] = site.Id,
        ["name"] = site.Name,
        ["latitude"] = site.Latitude,
        ["longitude"] = site.Longitude,
        ["radius_meters"] = site.RadiusMeters,
    };

    private static Dictionary<string, object?> ShiftFields(EmployeeShift shift) => new(StringComparer.Ordinal)
    {
        ["id"] = shift.Id,
        ["work_site_id"] = shift.WorkSiteId,
        ["starts_at"] = shift.StartsAt,
        ["ends_at"] = shift.EndsAt,
        ["shift_type"] = shift.ShiftType,
    };
}
