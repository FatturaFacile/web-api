// <copyright file="GetPayrollSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Handles <see cref="GetPayrollSummaryQuery"/>. The absences are the approved leave requests of leave management that overlap the
/// month (their country is the one of the request) with the INPS protocols, SUVA claims and INAIL claims of the month; an employee with a
/// ledger of the year but no absence is listed too, with the vacation curtailment.
/// </summary>
/// <param name="requests">The leave requests.</param>
/// <param name="employees">The employees.</param>
/// <param name="ledgers">The ledgers.</param>
/// <param name="secrets">The protector of the sensitive fields.</param>
/// <param name="actors">The actors.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPayrollSummaryQueryHandler(
    IRepository<LmLeaveRequest> requests,
    IRepository<Employee> employees,
    IRepository<LmAccrualLedger> ledgers,
    LmSecrets secrets,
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

    private static IReadOnlyList<string> Append(IReadOnlyList<string> known, string? value) => value is null ? known : [.. known, value];

    private LmPayrollEmployeeDto Add(LmPayrollEmployeeDto row, LmLeaveRequest leave)
    {
        var byType = new Dictionary<string, decimal>(row.ByLeaveType, StringComparer.Ordinal);
        byType[leave.LeaveType] = LmDecimal.Round2(byType.GetValueOrDefault(leave.LeaveType) + leave.RequestedHours);
        return row with
        {
            TotalAbsenceDays = LmDecimal.Round2(row.TotalAbsenceDays + leave.RequestedDays),
            TotalAbsenceHours = LmDecimal.Round2(row.TotalAbsenceHours + leave.RequestedHours),
            ByLeaveType = byType,
            InpsPucProtocols = Append(row.InpsPucProtocols, secrets.Reveal(leave.InpsMedicalCertificateProtocolNumber)),
            SuvaClaims = Append(row.SuvaClaims, secrets.Reveal(leave.SuvaClaimNumber)),
            InailClaims = Append(row.InailClaims, secrets.Reveal(leave.InailClaimNumber)),
        };
    }

    private async Task<IReadOnlyList<LmPayrollEmployeeDto>> HandleCoreAsync(GetPayrollSummaryQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow();
        var year = request.Year ?? now.Year;
        var month = request.Month ?? now.Month;
        var country = string.IsNullOrEmpty(request.Country) ? null : request.Country.ToUpperInvariant();
        var monthStart = new DateOnly(year, month, 1);
        var monthEnd = new DateOnly(year, month, DateTime.DaysInMonth(year, month));
        var approved = (await requests.ListAsync(
            x => x.Status == LmRequestStatuses.Approved && x.StartDate <= monthEnd && x.EndDate >= monthStart,
            cancellationToken).ConfigureAwait(false)).Where(x => country is null || string.Equals(x.Country, country, StringComparison.Ordinal)).ToList();
        var yearLedgers = await ledgers.ListAsync(x => x.FiscalYear == year, cancellationToken).ConfigureAwait(false);
        Guid[] employeeIds = [.. approved.Select(x => x.EmployeeId).Concat(yearLedgers.Select(x => x.EmployeeId)).Distinct()];
        var people = (await employees.ListAsync(x => employeeIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var curtailment = yearLedgers.GroupBy(x => x.EmployeeId).ToDictionary(g => g.Key, g => g.Sum(x => x.CurtailmentReductionYtd));

        Dictionary<Guid, LmPayrollEmployeeDto> byEmployee = [];
        foreach (var leave in approved.OrderBy(x => x.StartDate).ThenBy(x => x.RequestNumber, StringComparer.Ordinal))
        {
            var row = byEmployee.TryGetValue(leave.EmployeeId, out var known)
                ? known
                : Empty(leave.EmployeeId, people.GetValueOrDefault(leave.EmployeeId), leave.Country, year, month, curtailment.GetValueOrDefault(leave.EmployeeId));
            byEmployee[leave.EmployeeId] = Add(row, leave);
        }

        foreach (var group in yearLedgers.GroupBy(x => x.EmployeeId).Where(g => !byEmployee.ContainsKey(g.Key) && people.ContainsKey(g.Key)))
        {
            var first = group.First().Country;
            if (country is not null && !string.Equals(country, first, StringComparison.Ordinal))
            {
                continue;
            }

            byEmployee[group.Key] = Empty(group.Key, people[group.Key], first, year, month, curtailment.GetValueOrDefault(group.Key));
        }

        return [.. byEmployee.Values];
    }
}
