// <copyright file="PermitAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Finds the Swiss permits of the employees that have expired or are about to.</summary>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="employees">The employees.</param>
public sealed class PermitAudit(IRepository<PayrollEmployeeProfile> profiles, PayrollEmployees employees)
{
    /// <summary>The warning window used when the request gives none.</summary>
    public const int DefaultWarningDays = 90;

    /// <summary>The shortest warning window.</summary>
    public const int MinimumWarningDays = 1;

    /// <summary>The longest warning window.</summary>
    public const int MaximumWarningDays = 365;

    /// <summary>Audits the permits.</summary>
    /// <param name="asOf">The day of the audit.</param>
    /// <param name="warningDays">The warning window in days, kept between 1 and 365.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The audit.</returns>
    public async Task<PermitAlertsDto> AuditAsync(DateOnly asOf, int warningDays, CancellationToken cancellationToken)
    {
        var window = Math.Clamp(warningDays, MinimumWarningDays, MaximumWarningDays);
        var limit = asOf.AddDays(window);
        var rows = await profiles.ListAsync(p => p.SwissPermitValidUntil != null && p.SwissPermitValidUntil <= limit, cancellationToken).ConfigureAwait(false);
        var known = await employees.ByIdAsync([.. rows.Select(p => p.EmployeeId).Distinct()], cancellationToken).ConfigureAwait(false);
        var alerts = rows
            .Where(p => known.ContainsKey(p.EmployeeId))
            .Select(p => Alert(p, known[p.EmployeeId].FullName, asOf))
            .OrderBy(a => a.ValidUntil)
            .ThenBy(a => a.EmployeeName, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return new PermitAlertsDto
        {
            AsOf = asOf,
            WarningDays = window,
            ExpiredCount = alerts.Count(a => string.Equals(a.Status, PermitAlertStatuses.Expired, StringComparison.Ordinal)),
            ExpiringCount = alerts.Count(a => string.Equals(a.Status, PermitAlertStatuses.Expiring, StringComparison.Ordinal)),
            Alerts = alerts,
        };
    }

    private static PermitAlertDto Alert(PayrollEmployeeProfile profile, string name, DateOnly asOf)
    {
        var until = profile.SwissPermitValidUntil!.Value;
        return new PermitAlertDto
        {
            EmployeeId = profile.EmployeeId,
            EmployeeName = name,
            PermitType = profile.SwissPermitType,
            ValidUntil = until,
            DaysRemaining = until.DayNumber - asOf.DayNumber,
            Status = until < asOf ? PermitAlertStatuses.Expired : PermitAlertStatuses.Expiring,
        };
    }
}
