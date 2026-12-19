// <copyright file="EvaluateComportoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Handles <see cref="EvaluateComportoQuery"/>. The absences are the leave requests of human resources whose leave type is of the
/// category sick (comporto) or sick, accident, military or unpaid (curtailment). The window and ceiling of the comporto come from the
/// active sick leave policy of the country, the grace months and the vacation entitlement from its active annual vacation policy
/// (the defaults of <see cref="LmAbsenceRules"/> when there is none); the vacation deadline alerts are read from the ledgers of the
/// year, and "apply_curtailment" writes the reduction to the vacation ledger.
/// </summary>
/// <param name="employees">The employees.</param>
/// <param name="requests">The leave requests.</param>
/// <param name="types">The leave types.</param>
/// <param name="policies">The entitlement policies.</param>
/// <param name="ledgers">The accrual ledgers.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class EvaluateComportoQueryHandler(
    IRepository<Employee> employees,
    IRepository<LeaveRequest> requests,
    IRepository<LeaveType> types,
    IRepository<LmEntitlementPolicy> policies,
    IRepository<LmAccrualLedger> ledgers,
    LmActors actors,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<EvaluateComportoQuery, LmComportoEvaluationDto>
{
    private const string SickCategory = "sick";

    private static readonly string[] CurtailingCategories = ["sick", "accident", "military", "unpaid"];

    /// <inheritdoc/>
    public Task<LmComportoEvaluationDto> Handle(EvaluateComportoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmComportoEvaluationDto> HandleCoreAsync(EvaluateComportoQuery request, CancellationToken cancellationToken)
    {
        var parsed = Guid.TryParse(request.EmployeeId, out var employeeId);
        var manager = await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false);
        if (!manager)
        {
            var me = actors.RequireUserId();
            var owns = parsed && await employees.AnyAsync(x => x.Id == employeeId && x.UserId == me, cancellationToken).ConfigureAwait(false);
            if (!owns || request.ApplyCurtailment)
            {
                throw LmErrors.Forbidden();
            }
        }

        var employee = (parsed ? await employees.GetByIdAsync(employeeId, cancellationToken).ConfigureAwait(false) : null) ?? throw LmErrors.EmployeeNotFound();

        var now = clock.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        var year = request.FiscalYear ?? today.Year;
        var country = string.IsNullOrEmpty(request.Country) ? LmAbsenceRules.CountryOf(employee) : request.Country.ToUpperInvariant();
        var sickPolicy = await PolicyAsync(country, LmLeaveTypeCodes.SickLeave, cancellationToken).ConfigureAwait(false);
        var vacationPolicy = await PolicyAsync(country, LmLeaveTypeCodes.AnnualVacation, cancellationToken).ConfigureAwait(false);

        var windowMonths = sickPolicy?.ComportoWindowMonths ?? LmAbsenceRules.DefaultWindowMonths;
        var maxDays = sickPolicy?.ComportoMaxDays ?? LmAbsenceRules.DefaultMaxDays;
        var windowStart = today.AddMonths(-windowMonths);
        var sick = await AbsencesAsync(employee.Id, [SickCategory], windowStart, DateOnly.MaxValue, approvedOnly: false, cancellationToken).ConfigureAwait(false);
        var yearStart = new DateOnly(year, 1, 1);
        var yearEnd = new DateOnly(year, 12, 31);
        var curtailing = await AbsencesAsync(employee.Id, CurtailingCategories, yearStart, yearEnd, approvedOnly: true, cancellationToken).ConfigureAwait(false);

        var curtailment = LmAbsenceRules.Curtailment(
            curtailing.Select(x => (x.StartDate, x.EndDate)),
            year,
            vacationPolicy?.AnnualEntitlement ?? LmAbsenceRules.StatutoryVacationDays,
            vacationPolicy?.ChCurtailmentGraceMonths ?? LmAbsenceRules.DefaultGraceMonths,
            applicable: string.Equals(country, LmCountries.Switzerland, StringComparison.Ordinal));
        if (request.ApplyCurtailment && curtailment.Applicable && curtailment.ReductionDays > 0m)
        {
            var applied = await ApplyAsync(employee.Id, year, curtailment.ReductionDays, vacationPolicy, today, cancellationToken).ConfigureAwait(false);
            curtailment = curtailment with { AppliedToLedger = applied };
        }

        return new LmComportoEvaluationDto
        {
            EmployeeId = employee.Id,
            EmployeeName = employee.FullName,
            FiscalYear = year,
            Country = country,
            ItalianComporto = LmAbsenceRules.Comporto(
                sick.Select(x => (x.StartDate, x.EndDate, x.TotalDays)),
                windowStart,
                windowMonths,
                maxDays,
                applicable: string.Equals(country, LmCountries.Italy, StringComparison.Ordinal)),
            SwissCurtailment = curtailment,
            VacationDeadlineAlerts = await AlertsAsync(employee.Id, year, cancellationToken).ConfigureAwait(false),
        };
    }

    private async Task<LmEntitlementPolicy?> PolicyAsync(string country, string leaveType, CancellationToken cancellationToken) =>
        (await policies.ListAsync(x => x.IsActive && x.Country == country && x.LeaveType == leaveType, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.Code, StringComparer.Ordinal)
            .FirstOrDefault();

    private async Task<bool> ApplyAsync(Guid employeeId, int year, decimal reduction, LmEntitlementPolicy? policy, DateOnly today, CancellationToken cancellationToken)
    {
        var ledger = (await ledgers.ListAsync(
            x => x.EmployeeId == employeeId && x.FiscalYear == year && x.LeaveType == LmLeaveTypeCodes.AnnualVacation,
            cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (ledger is null)
        {
            return false;
        }

        ledger.CurtailmentReductionYtd = LmDecimal.Round2(reduction);
        LmAccrualRules.Refresh(ledger, policy, today);
        ledgers.Update(ledger);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task<IReadOnlyList<LmDeadlineAlertDto>> AlertsAsync(Guid employeeId, int year, CancellationToken cancellationToken)
    {
        var found = await ledgers.ListAsync(
            x => x.EmployeeId == employeeId && x.FiscalYear == year && x.ExpirationDeadlineDate != null,
            cancellationToken).ConfigureAwait(false);
        return
        [
            .. found.Where(x => x.ExpiringCarryOverAmount > 0m).OrderBy(x => x.LeaveType, StringComparer.Ordinal).Select(x => new LmDeadlineAlertDto
            {
                LeaveType = x.LeaveType,
                FiscalYear = x.FiscalYear,
                DeadlineDate = x.ExpirationDeadlineDate is { } deadline ? LmDates.Text(deadline) : string.Empty,
                ExpiringAmount = x.ExpiringCarryOverAmount,
                AlertLevel = x.DeadlineAlertLevel,
            }),
        ];
    }

    private async Task<IReadOnlyList<LeaveRequest>> AbsencesAsync(Guid employeeId, string[] categories, DateOnly from, DateOnly to, bool approvedOnly, CancellationToken cancellationToken)
    {
        var typeIds = (await types.ListAsync(x => categories.Contains(x.Category), cancellationToken).ConfigureAwait(false)).Select(x => x.Id).ToArray();
        string[] statuses = approvedOnly ? [LeaveRequestStatuses.Approved] : [LeaveRequestStatuses.Approved, LeaveRequestStatuses.Pending];
        var found = await requests.ListAsync(x => x.EmployeeId == employeeId && typeIds.Contains(x.LeaveTypeId) && statuses.Contains(x.Status), cancellationToken).ConfigureAwait(false);
        return [.. found.Where(x => x.EndDate >= from && x.StartDate <= to)];
    }
}
