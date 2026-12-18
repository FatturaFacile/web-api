// <copyright file="GetHcmDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.Reconciliation;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>Handles <see cref="GetHcmDashboardQuery"/>.</summary>
/// <param name="employees">The personnel records.</param>
/// <param name="departments">The departments.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="permits">The work permits.</param>
/// <param name="certifications">The certifications.</param>
/// <param name="leaves">The leave requests.</param>
/// <param name="leaveTypes">The leave types.</param>
/// <param name="checker">The payroll reconciliation.</param>
/// <param name="clock">The clock.</param>
public sealed class GetHcmDashboardQueryHandler(
    IRepository<HrEmployeeRecord> employees,
    IRepository<Department> departments,
    IRepository<EmploymentContract> contracts,
    IRepository<WorkPermitProfile> permits,
    IRepository<Certification> certifications,
    IRepository<LeaveRequest> leaves,
    IRepository<LeaveType> leaveTypes,
    PayrollReconciliationChecker checker,
    TimeProvider clock) : IRequestHandler<GetHcmDashboardQuery, HcmDashboardDto>
{
    private const int DefaultDays = 60;
    private const int ItemLimit = 25;
    private const int PendingLeaveLimit = 10;
    private const int TopDepartments = 5;
    private const string Candidate = "candidate";
    private const string Expiring = "expiring";
    private const string Expired = "expired";

    /// <inheritdoc/>
    public Task<HcmDashboardDto> Handle(GetHcmDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Format(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static HcmExpiryListDto List(IEnumerable<HcmExpiryItemDto> items)
    {
        var sorted = items.OrderBy(x => x.ExpiresOn).ThenBy(x => x.EmployeeId).ToList();
        return new HcmExpiryListDto(sorted.Count, [.. sorted.Take(ItemLimit)]);
    }

    private async Task<HcmDashboardDto> HandleCoreAsync(GetHcmDashboardQuery request, CancellationToken cancellationToken)
    {
        var today = TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime);
        var days = request.Days ?? DefaultDays;
        var previous = new DateOnly(today.Year, today.Month, 1).AddMonths(-1);
        var (year, month) = request.Year is { } y && request.Month is { } m ? (y, m) : (previous.Year, previous.Month);
        var people = (await employees.ListAsync(x => x.EmploymentStatus != Candidate, cancellationToken).ConfigureAwait(false)).ToList();
        var report = await checker.CheckAsync(year, month, cancellationToken).ConfigureAwait(false);
        return new HcmDashboardDto
        {
            AsOf = Format(today),
            WindowDays = days,
            Headcount = await HeadcountAsync(people, today, cancellationToken).ConfigureAwait(false),
            Expiring = await ExpiringAsync(people, today, days, cancellationToken).ConfigureAwait(false),
            PendingLeaveApprovals = await PendingLeaveAsync(today, cancellationToken).ConfigureAwait(false),
            PayrollReadiness = new HcmPayrollReadinessDto(year, month, report.ClosingStatus, report.BlockingCount, report.WarningCount, report.BlockingCount == 0),
        };
    }

    private async Task<HcmHeadcountDto> HeadcountAsync(IReadOnlyList<HrEmployeeRecord> people, DateOnly today, CancellationToken cancellationToken)
    {
        var inService = people.Where(x => x.HireDate <= today && (x.TerminationDate is null || x.TerminationDate >= today)).ToList();
        var byStatus = inService
            .Where(x => !EmploymentStatuses.Departed.Contains(x.EmploymentStatus, StringComparer.Ordinal))
            .GroupBy(x => x.EmploymentStatus, StringComparer.Ordinal)
            .ToDictionary(x => x.Key, x => x.Count(), StringComparer.Ordinal);
        var yearAgo = today.AddYears(-1);
        var names = (await departments.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.Name);
        return new HcmHeadcountDto
        {
            Total = inService.Count,
            Active = byStatus.GetValueOrDefault(EmploymentStatuses.Active),
            Probation = byStatus.GetValueOrDefault(EmploymentStatuses.Probation),
            OnLeave = byStatus.GetValueOrDefault("on_leave") + byStatus.GetValueOrDefault(EmploymentStatuses.ParentalLeave),
            Suspended = byStatus.GetValueOrDefault(EmploymentStatuses.Suspended),
            TerminatedLast12m = people.Count(x => x.TerminationDate is { } ended && ended >= yearAgo && ended <= today),
            ByEmploymentType = [.. inService.GroupBy(x => x.EmploymentType, StringComparer.Ordinal).Select(x => new HcmCountDto(x.Key, x.Count())).OrderByDescending(x => x.Count).ThenBy(x => x.Key, StringComparer.Ordinal)],
            ByDepartment =
            [
                .. inService.GroupBy(x => x.DepartmentId)
                    .Select(x => new HcmDepartmentCountDto(x.Key, x.Key is { } id ? names.GetValueOrDefault(id) : null, x.Count()))
                    .OrderByDescending(x => x.Headcount).ThenBy(x => x.DepartmentName, StringComparer.Ordinal)
                    .Take(TopDepartments),
            ],
        };
    }

    private async Task<HcmExpiringDto> ExpiringAsync(IReadOnlyList<HrEmployeeRecord> people, DateOnly today, int days, CancellationToken cancellationToken)
    {
        var until = today.AddDays(days);
        var names = people.ToDictionary(x => x.Id, x => x.FullName);
        string? NameOf(Guid? id) => id is { } known ? names.GetValueOrDefault(known) : null;
        int Remaining(DateOnly day) => day.DayNumber - today.DayNumber;
        var probations = people
            .Where(x => !string.Equals(x.EmploymentStatus, EmploymentStatuses.Terminated, StringComparison.Ordinal) && x.ConfirmationDate is null && x.ProbationEndDate >= today && x.ProbationEndDate <= until)
            .Select(x => new HcmExpiryItemDto(x.Id, x.FullName, x.EmployeeNumber, x.ProbationEndDate!.Value, Remaining(x.ProbationEndDate.Value), Expiring));
        var ending = (await contracts.ListAsync(x => x.IsActive && x.EndDate >= today && x.EndDate <= until, cancellationToken).ConfigureAwait(false))
            .Select(x => new HcmExpiryItemDto(x.EmployeeId, NameOf(x.EmployeeId), x.ContractNumber, x.EndDate!.Value, Remaining(x.EndDate.Value), Expiring));
        var expiringPermits = (await permits.ListAsync(x => x.PermitExpiryDate != null && x.PermitExpiryDate <= until, cancellationToken).ConfigureAwait(false))
            .Select(x => new HcmExpiryItemDto(x.EmployeeId, NameOf(x.EmployeeId), x.PermitType, x.PermitExpiryDate!.Value, Remaining(x.PermitExpiryDate.Value), x.PermitExpiryDate < today ? Expired : Expiring));
        var expiringCertificates = (await certifications.ListAsync(x => x.EmployeeId != null && x.ExpiryDate >= today && x.ExpiryDate <= until && x.Status == "active", cancellationToken).ConfigureAwait(false))
            .Select(x => new HcmExpiryItemDto(x.EmployeeId, NameOf(x.EmployeeId), x.Code, x.ExpiryDate!.Value, Remaining(x.ExpiryDate.Value), Expiring));
        return new HcmExpiringDto
        {
            Contracts = List(ending),
            Probations = List(probations),
            WorkPermits = List(expiringPermits),
            SafetyCertificates = List(expiringCertificates),
        };
    }

    private async Task<HcmPendingLeavesDto> PendingLeaveAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var pending = await leaves.ListAsync(x => x.Status == LeaveRequestStatuses.Pending, cancellationToken).ConfigureAwait(false);
        var ids = pending.Select(x => x.EmployeeId).Distinct().ToList();
        Dictionary<Guid, string> names = [];
        if (ids.Count > 0)
        {
            foreach (var person in await employees.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false))
            {
                names[person.Id] = person.FullName;
            }
        }

        var types = (await leaveTypes.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.Code);
        var items = pending
            .Select(x => new HcmPendingLeaveDto(
                x.Id,
                "human_resources",
                x.EmployeeId,
                names.GetValueOrDefault(x.EmployeeId),
                types.GetValueOrDefault(x.LeaveTypeId),
                x.StartDate,
                x.EndDate,
                x.TotalDays,
                x.CreatedAt,
                x.CreatedAt is { } at ? Math.Max(0, today.DayNumber - DateOnly.FromDateTime(at).DayNumber) : 0))
            .OrderByDescending(x => x.DaysWaiting).ThenBy(x => x.RequestId)
            .ToList();
        return new HcmPendingLeavesDto(items.Count, items.Count == 0 ? 0 : items.Max(x => x.DaysWaiting), [.. items.Take(PendingLeaveLimit)]);
    }
}
