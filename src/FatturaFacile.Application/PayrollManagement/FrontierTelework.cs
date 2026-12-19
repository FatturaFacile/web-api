// <copyright file="FrontierTelework.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The work location ledger of the cross-border employees and what is derived from it: the teleworking ratio against the 25 % threshold and the HR dashboard.</summary>
/// <param name="logs">The work location ledger.</param>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="frontier">The frontier profiles.</param>
/// <param name="employees">The employees.</param>
public sealed class FrontierTelework(
    IRepository<PayrollFrontierWorkLog> logs,
    IRepository<PayrollEmployeeProfile> profiles,
    FrontierProfiles frontier,
    PayrollEmployees employees)
{
    /// <summary>Summarizes the days of a worker.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="rows">The days logged.</param>
    /// <param name="rules">The rules of the year.</param>
    /// <returns>The teleworking position.</returns>
    public static FrontierTeleworkSummaryDto Summarize(Employee employee, int year, IEnumerable<PayrollFrontierWorkLog> rows, FrontierRules rules)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(rows);
        IReadOnlyList<FrontierWorkEntry> entries = [.. rows.Select(row => new FrontierWorkEntry(row.WorkDate, row.Location, row.DayFraction))];
        return TeleworkThresholdMonitor.Summarize(year, employee.HireDate, employee.TerminationDate, employee.FteRatio, entries, rules);
    }

    /// <summary>Lists the days of a worker in a year.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The days logged.</returns>
    public Task<IReadOnlyList<PayrollFrontierWorkLog>> YearLogsAsync(Guid employeeId, int year, CancellationToken cancellationToken)
    {
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        return logs.ListAsync(l => l.EmployeeId == employeeId && l.WorkDate >= first && l.WorkDate <= last, cancellationToken);
    }

    /// <summary>Summarizes the year of a worker.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The teleworking position.</returns>
    public Task<FrontierTeleworkSummaryDto> YearSummaryAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return YearSummaryCoreAsync(employee, year, cancellationToken);
    }

    /// <summary>Builds the HR dashboard of the teleworking threshold.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    public async Task<FrontierDashboardDto> DashboardAsync(int year, CancellationToken cancellationToken)
    {
        var rules = frontier.RulesOf(year);
        var italians = await profiles.ListAsync(p => p.ResidenceCountry == "IT", cancellationToken).ConfigureAwait(false);
        var ids = italians.Select(p => p.EmployeeId).ToList();
        var people = await employees.ByIdAsync(ids, cancellationToken).ConfigureAwait(false);
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var rows = await logs.ListAsync(l => ids.Contains(l.EmployeeId) && l.WorkDate >= first && l.WorkDate <= last, cancellationToken).ConfigureAwait(false);
        var byEmployee = rows.ToLookup(l => l.EmployeeId);
        var nights = await frontier.NightsAsync(year, cancellationToken).ConfigureAwait(false);
        var codes = italians.Select(p => p.FrontierMunicipalityIstat).OfType<string>().Where(code => code.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        var places = await frontier.MunicipalitiesAsync(codes, cancellationToken).ConfigureAwait(false);

        List<FrontierDashboardWorkerDto> workers = [];
        foreach (var profile in italians)
        {
            var place = profile.FrontierMunicipalityIstat is { Length: > 0 } code && places.TryGetValue(code, out var found) ? found : null;
            var regime = FrontierProfiles.Classify(profile, nights.GetValueOrDefault(profile.EmployeeId), place, rules).EffectiveRegime;
            if (!people.TryGetValue(profile.EmployeeId, out var employee) || string.Equals(regime, PayrollFrontierRegimes.NotCovered, StringComparison.Ordinal))
            {
                continue;
            }

            workers.Add(FrontierDashboardWorkerDto.Of(employee.Id, employee.FullName, regime, Summarize(employee, year, byEmployee[employee.Id], rules)));
        }

        return new FrontierDashboardDto
        {
            Year = year,
            Thresholds = new FrontierThresholdsDto { Warning = (double)rules.WarningPercent, Critical = (double)rules.CriticalPercent, Breach = (double)rules.BreachPercent },
            Kpis = Kpis(workers),
            Workers = [.. workers.OrderByDescending(w => w.ProjectedRatioPercent)],
        };
    }

    private static FrontierKpisDto Kpis(List<FrontierDashboardWorkerDto> workers)
    {
        var old = workers.Count(w => string.Equals(w.Regime, PayrollFrontierRegimes.Old, StringComparison.Ordinal));
        return new FrontierKpisDto
        {
            TotalFrontierWorkers = workers.Count,
            OldRegime = old,
            NewRegime = workers.Count - old,
            WarningZone = workers.Count(w => FrontierTeleworkLevels.Severity(w.Level) >= 1),
            AtRisk = workers.Count(w => FrontierTeleworkLevels.Severity(w.Level) >= 2),
            Breached = workers.Count(w => FrontierTeleworkLevels.Severity(w.Level) == 3),
        };
    }

    private async Task<FrontierTeleworkSummaryDto> YearSummaryCoreAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        var rows = await YearLogsAsync(employee.Id, year, cancellationToken).ConfigureAwait(false);
        return Summarize(employee, year, rows, frontier.RulesOf(year));
    }
}
