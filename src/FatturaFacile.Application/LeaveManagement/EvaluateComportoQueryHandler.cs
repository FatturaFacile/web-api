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
/// category sick (comporto) or sick, accident, military or unpaid (curtailment); the window, the ceiling and the grace months are the
/// defaults of <see cref="LmAbsenceRules"/> until the entitlement policies of leave management exist.
/// </summary>
/// <param name="employees">The employees.</param>
/// <param name="requests">The leave requests.</param>
/// <param name="types">The leave types.</param>
/// <param name="actors">The actors.</param>
/// <param name="clock">The clock.</param>
public sealed class EvaluateComportoQueryHandler(
    IRepository<Employee> employees,
    IRepository<LeaveRequest> requests,
    IRepository<LeaveType> types,
    LmActors actors,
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

        var windowStart = today.AddMonths(-LmAbsenceRules.DefaultWindowMonths);
        var sick = await AbsencesAsync(employee.Id, [SickCategory], windowStart, DateOnly.MaxValue, approvedOnly: false, cancellationToken).ConfigureAwait(false);
        var yearStart = new DateOnly(year, 1, 1);
        var yearEnd = new DateOnly(year, 12, 31);
        var curtailing = await AbsencesAsync(employee.Id, CurtailingCategories, yearStart, yearEnd, approvedOnly: true, cancellationToken).ConfigureAwait(false);

        return new LmComportoEvaluationDto
        {
            EmployeeId = employee.Id,
            EmployeeName = employee.FullName,
            FiscalYear = year,
            Country = country,
            ItalianComporto = LmAbsenceRules.Comporto(
                sick.Select(x => (x.StartDate, x.EndDate, x.TotalDays)),
                windowStart,
                LmAbsenceRules.DefaultWindowMonths,
                LmAbsenceRules.DefaultMaxDays,
                applicable: string.Equals(country, LmCountries.Italy, StringComparison.Ordinal)),
            SwissCurtailment = LmAbsenceRules.Curtailment(
                curtailing.Select(x => (x.StartDate, x.EndDate)),
                year,
                LmAbsenceRules.StatutoryVacationDays,
                LmAbsenceRules.DefaultGraceMonths,
                applicable: string.Equals(country, LmCountries.Switzerland, StringComparison.Ordinal)),
            VacationDeadlineAlerts = [],
        };
    }

    private async Task<IReadOnlyList<LeaveRequest>> AbsencesAsync(Guid employeeId, string[] categories, DateOnly from, DateOnly to, bool approvedOnly, CancellationToken cancellationToken)
    {
        var typeIds = (await types.ListAsync(x => categories.Contains(x.Category), cancellationToken).ConfigureAwait(false)).Select(x => x.Id).ToArray();
        string[] statuses = approvedOnly ? [LeaveRequestStatuses.Approved] : [LeaveRequestStatuses.Approved, LeaveRequestStatuses.Pending];
        var found = await requests.ListAsync(x => x.EmployeeId == employeeId && typeIds.Contains(x.LeaveTypeId) && statuses.Contains(x.Status), cancellationToken).ConfigureAwait(false);
        return [.. found.Where(x => x.EndDate >= from && x.StartDate <= to)];
    }
}
