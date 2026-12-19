// <copyright file="RosterAbsenceSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Finds what keeps an employee from a shift: leave (human resources and leave management) and mandatory certificates that are revoked or expired.</summary>
/// <param name="leave">The leave requests of human resources.</param>
/// <param name="managedLeave">The leave requests of leave management.</param>
/// <param name="certifications">The certifications.</param>
public sealed class RosterAbsenceSource(IRepository<LeaveRequest> leave, IRepository<LmLeaveRequest> managedLeave, IRepository<Certification> certifications)
{
    private const string Pending = "pending_approval";

    /// <summary>Lists the findings of the leave of an employee in a window: approved leave blocks, requested leave warns.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The findings.</returns>
    public async Task<IReadOnlyList<RosterIssue>> LeaveIssuesAsync(Guid employeeId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var statuses = new[] { LeaveRequestStatuses.Approved, Pending };
        var hr = await leave.ListAsync(x => x.EmployeeId == employeeId && statuses.Contains(x.Status) && x.StartDate <= to && x.EndDate >= from, cancellationToken).ConfigureAwait(false);
        var managed = await managedLeave.ListAsync(x => x.EmployeeId == employeeId && statuses.Contains(x.Status) && x.StartDate <= to && x.EndDate >= from, cancellationToken).ConfigureAwait(false);
        return
        [
            .. hr.Select(x => LeaveIssue(x.Id, x.Status, x.StartDate, x.EndDate)),
            .. managed.Select(x => LeaveIssue(x.Id, x.Status, x.StartDate, x.EndDate)),
        ];
    }

    /// <summary>Lists the mandatory certificates of an employee that are revoked or expired on a day.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="day">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The findings.</returns>
    public async Task<IReadOnlyList<RosterIssue>> CertificationIssuesAsync(Guid employeeId, DateOnly day, CancellationToken cancellationToken)
    {
        var mandatory = await certifications.ListAsync(x => x.EmployeeId == employeeId && x.IsMandatory, cancellationToken).ConfigureAwait(false);
        return
        [
            .. mandatory
                .Where(x => string.Equals(x.Status, "revoked", StringComparison.Ordinal) || (x.ExpiryDate is { } expiry && expiry < day))
                .Select(x => RosterIssue.Blocking(
                    "SAFETY.CERTIFICATION_INVALID",
                    ("certification_code", x.Code),
                    ("certification_name", x.Name),
                    ("expired_on", x.ExpiryDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)))),
        ];
    }

    private static RosterIssue LeaveIssue(Guid id, string status, DateOnly from, DateOnly to)
    {
        (string, object?)[] figures =
        [
            ("leave_request_id", id),
            ("from", from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            ("to", to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
        ];
        return string.Equals(status, LeaveRequestStatuses.Approved, StringComparison.Ordinal)
            ? RosterIssue.Blocking("LEAVE.APPROVED_CONFLICT", figures)
            : RosterIssue.Warning("LEAVE.PENDING_CONFLICT", figures);
    }
}
