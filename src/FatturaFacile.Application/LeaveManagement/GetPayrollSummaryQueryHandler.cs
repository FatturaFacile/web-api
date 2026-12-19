// <copyright file="GetPayrollSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Handles <see cref="GetPayrollSummaryQuery"/>. The absences are the approved leave requests of human resources that overlap the month
/// (their country is the one of the employee); an employee with a ledger of the year but no absence is listed too, with the vacation
/// curtailment. The INPS, SUVA and INAIL references stay empty until leave management keeps its own requests (T1-187).
/// </summary>
/// <param name="requests">The leave requests.</param>
/// <param name="types">The leave types.</param>
/// <param name="employees">The employees.</param>
/// <param name="ledgers">The ledgers.</param>
/// <param name="actors">The actors.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPayrollSummaryQueryHandler(
    IRepository<LeaveRequest> requests,
    IRepository<LeaveType> types,
    IRepository<Employee> employees,
    IRepository<LmAccrualLedger> ledgers,
    LmActors actors,
    TimeProvider clock)
    : IRequestHandler<GetPayrollSummaryQuery, IReadOnlyList<LmPayrollEmployeeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LmPayrollEmployeeDto>> Handle(GetPayrollSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static LmPayrollEmployeeDto Empty(Guid employeeId, Employee? employee, string country, int year, int month, decimal curtailment) => new()
    {
        EmployeeId = employeeId,
        EmployeeNumber = employee?.EmployeeNumber,
        EmployeeName = employee?.FullName,
        Country = country,
        Year = year,
        Month = month,
        CurtailmentReductionDays = curtailment,
    };

    private async Task<IReadOnlyList<LmPayrollEmployeeDto>> HandleCoreAsync(GetPayrollSummaryQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow();
        var year = request.Year ?? now.Year;
        var month = request.Month ?? now.Month;
        var country = string.IsNullOrEmpty(request.Country) ? null : request.Country.ToUpperInvariant();
        var monthStart = new DateOnly(year, month, 1);
        var monthEnd = new DateOnly(year, month, DateTime.DaysInMonth(year, month));
        var approved = await requests.ListAsync(
            x => x.Status == LeaveRequestStatuses.Approved && x.StartDate <= monthEnd && x.EndDate >= monthStart,
            cancellationToken).ConfigureAwait(false);
        var yearLedgers = await ledgers.ListAsync(x => x.FiscalYear == year, cancellationToken).ConfigureAwait(false);
        Guid[] employeeIds = [.. approved.Select(x => x.EmployeeId).Concat(yearLedgers.Select(x => x.EmployeeId)).Distinct()];
        var people = (await employees.ListAsync(x => employeeIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        Guid[] typeIds = [.. approved.Select(x => x.LeaveTypeId).Distinct()];
        var codes = (await types.ListAsync(x => typeIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.Code);
        var curtailment = yearLedgers.GroupBy(x => x.EmployeeId).ToDictionary(g => g.Key, g => g.Sum(x => x.CurtailmentReductionYtd));

        Dictionary<Guid, LmPayrollEmployeeDto> byEmployee = [];
        foreach (var leave in approved.OrderBy(x => x.StartDate).ThenBy(x => x.RequestNumber, StringComparer.Ordinal))
        {
            _ = people.TryGetValue(leave.EmployeeId, out var employee);
            var leaveCountry = employee is null ? LmCountries.Italy : LmAbsenceRules.CountryOf(employee);
            if (country is not null && !string.Equals(country, leaveCountry, StringComparison.Ordinal))
            {
                continue;
            }

            var row = byEmployee.TryGetValue(leave.EmployeeId, out var known)
                ? known
                : Empty(leave.EmployeeId, employee, leaveCountry, year, month, curtailment.GetValueOrDefault(leave.EmployeeId));
            var byType = new Dictionary<string, decimal>(row.ByLeaveType, StringComparer.Ordinal);
            var code = codes.GetValueOrDefault(leave.LeaveTypeId) ?? string.Empty;
            byType[code] = LmDecimal.Round2(byType.GetValueOrDefault(code) + leave.TotalHours);
            byEmployee[leave.EmployeeId] = row with
            {
                TotalAbsenceDays = LmDecimal.Round2(row.TotalAbsenceDays + leave.TotalDays),
                TotalAbsenceHours = LmDecimal.Round2(row.TotalAbsenceHours + leave.TotalHours),
                ByLeaveType = byType,
            };
        }

        foreach (var group in yearLedgers.GroupBy(x => x.EmployeeId).Where(g => !byEmployee.ContainsKey(g.Key) && people.ContainsKey(g.Key)))
        {
            var employee = people[group.Key];
            var first = group.First().Country;
            if (country is not null && !string.Equals(country, first, StringComparison.Ordinal))
            {
                continue;
            }

            byEmployee[group.Key] = Empty(group.Key, employee, first, year, month, curtailment.GetValueOrDefault(group.Key));
        }

        return [.. byEmployee.Values];
    }
}
