// <copyright file="FrontierCompensation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The data of the cantonal financial compensation to the municipalities of the border zone and its CSV file.</summary>
/// <param name="frontier">The frontier profiles.</param>
/// <param name="payslips">The payslips of the closed runs.</param>
/// <param name="logs">The work location ledger.</param>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="employees">The employees.</param>
/// <param name="labels">The labels of the documents.</param>
public sealed class FrontierCompensation(
    FrontierProfiles frontier,
    FrontierPayslips payslips,
    IRepository<PayrollFrontierWorkLog> logs,
    IRepository<PayrollEmployeeProfile> profiles,
    PayrollEmployees employees,
    FrontierLabels labels)
{
    private static readonly string[] ExchangeHeader = ["worker", "tax_code", "istat", "municipality", "regime", "days_ch", "gross_chf", "withholding_tax_chf"];

    private static readonly string[] HeaderKeys = ["comp_istat", "comp_name", "comp_province", "comp_workers", "comp_days", "comp_gross", "comp_tax"];

    /// <summary>Builds the days worked in Switzerland, the gross pay and the withholding tax by municipality of residence, for the workers of a regime.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="regimeFilter">The regime to keep: old, new or all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The compensation data.</returns>
    public async Task<FrontierCompensationDto> CompensationAsync(int year, string regimeFilter, CancellationToken cancellationToken)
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
        var amounts = await payslips.ClosedAmountsAsync(year, employeeId: null, cancellationToken).ConfigureAwait(false);

        var groups = new SortedDictionary<string, Group>(StringComparer.Ordinal);
        var unassigned = 0;
        foreach (var profile in italians)
        {
            var istat = profile.FrontierMunicipalityIstat;
            var place = istat is { Length: > 0 } && places.TryGetValue(istat, out var found) ? found : null;
            var regime = FrontierProfiles.Classify(profile, nights.GetValueOrDefault(profile.EmployeeId), place, rules).EffectiveRegime;
            if (!people.ContainsKey(profile.EmployeeId) || !Wanted(regime, regimeFilter))
            {
                continue;
            }

            if (string.IsNullOrEmpty(istat))
            {
                unassigned++;
                continue;
            }

            var paid = amounts.GetValueOrDefault(profile.EmployeeId, FrontierWithholdingAmounts.None);
            var swissDays = byEmployee[profile.EmployeeId].Where(l => PayrollFrontierWorkLocations.IsSwissWork(l.Location)).Sum(l => l.DayFraction);
            _ = groups.TryGetValue(istat, out var group);
            groups[istat] = new Group(group.Workers + 1, group.Days + swissDays, group.Gross + paid.Gross, group.Tax + paid.Tax);
        }

        var result = groups.Select(pair => Row(pair.Key, pair.Value, places.GetValueOrDefault(pair.Key))).ToList();
        return new FrontierCompensationDto
        {
            Year = year,
            Regime = regimeFilter,
            Rows = result,
            Totals = new FrontierCompensationTotalsDto
            {
                WorkersCount = result.Sum(r => r.WorkersCount),
                DaysWorkedCh = result.Sum(r => r.DaysWorkedCh),
                GrossChf = FrontierDecimals.Money(groups.Values.Sum(g => FrontierDecimals.Round(g.Gross))),
                WithholdingTaxChf = FrontierDecimals.Money(groups.Values.Sum(g => FrontierDecimals.Round(g.Tax))),
                UnassignedWorkers = unassigned,
            },
        };
    }

    /// <summary>Writes the compensation data as a CSV file with the labels in the language of the request.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="regimeFilter">The regime to keep: old, new or all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public async Task<FrontierCompensationFile> CompensationFileAsync(int year, string regimeFilter, CancellationToken cancellationToken)
    {
        var data = await CompensationAsync(year, regimeFilter, cancellationToken).ConfigureAwait(false);
        List<string> header = [];
        foreach (var key in HeaderKeys)
        {
            header.Add(await labels.TextAsync(key, cancellationToken).ConfigureAwait(false));
        }

        List<IReadOnlyList<string>> lines = [header];
        lines.AddRange(data.Rows.Select(Line));
        return new FrontierCompensationFile(
            CsvDocument.ToBytes(lines),
            "Ristorno_comuni_" + year.ToString(CultureInfo.InvariantCulture) + ".csv",
            await labels.TextAsync("comp_note", cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Writes the data exchanged with the Italian authorities as a CSV file: one line for each worker resident in Italy that the agreement covers.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public async Task<PayrollDownloadFile> ExchangeFileAsync(int year, CancellationToken cancellationToken)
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
        var amounts = await payslips.ClosedAmountsAsync(year, employeeId: null, cancellationToken).ConfigureAwait(false);

        List<IReadOnlyList<string>> lines = [ExchangeHeader];
        foreach (var profile in italians.Where(p => people.ContainsKey(p.EmployeeId)).OrderBy(p => people[p.EmployeeId].FullName, StringComparer.OrdinalIgnoreCase))
        {
            var istat = profile.FrontierMunicipalityIstat;
            var place = istat is { Length: > 0 } && places.TryGetValue(istat, out var found) ? found : null;
            var regime = FrontierProfiles.Classify(profile, nights.GetValueOrDefault(profile.EmployeeId), place, rules).EffectiveRegime;
            if (string.Equals(regime, PayrollFrontierRegimes.NotCovered, StringComparison.Ordinal))
            {
                continue;
            }

            var paid = amounts.GetValueOrDefault(profile.EmployeeId, FrontierWithholdingAmounts.None);
            var swissDays = byEmployee[profile.EmployeeId].Where(l => PayrollFrontierWorkLocations.IsSwissWork(l.Location)).Sum(l => l.DayFraction);
            lines.Add(
            [
                people[profile.EmployeeId].FullName,
                profile.ItalianTaxCode ?? string.Empty,
                istat ?? string.Empty,
                place?.Name ?? string.Empty,
                regime,
                FrontierDecimals.Days(swissDays),
                FrontierDecimals.Money(paid.Gross),
                FrontierDecimals.Money(paid.Tax),
            ]);
        }

        return new PayrollDownloadFile(
            string.Create(CultureInfo.InvariantCulture, $"Frontier_exchange_{year}.csv"),
            "text/csv; charset=utf-8",
            CsvDocument.ToBytes(lines));
    }

    private static bool Wanted(string regime, string regimeFilter)
    {
        var covered = !string.Equals(regime, PayrollFrontierRegimes.NotCovered, StringComparison.Ordinal);
        return covered && (string.Equals(regimeFilter, "all", StringComparison.Ordinal) || string.Equals(regime, regimeFilter, StringComparison.Ordinal));
    }

    private static FrontierCompensationRowDto Row(string istat, Group group, PayrollFrontierMunicipality? place) => new()
    {
        IstatCode = istat,
        Name = place?.Name,
        Province = place?.Province,
        WorkersCount = group.Workers,
        DaysWorkedCh = (double)FrontierDecimals.Round(group.Days),
        GrossChf = FrontierDecimals.Money(group.Gross),
        WithholdingTaxChf = FrontierDecimals.Money(group.Tax),
    };

    private static IReadOnlyList<string> Line(FrontierCompensationRowDto row) =>
    [
        row.IstatCode,
        row.Name ?? string.Empty,
        row.Province ?? string.Empty,
        row.WorkersCount.ToString(CultureInfo.InvariantCulture),
        FrontierDecimals.Days((decimal)row.DaysWorkedCh),
        row.GrossChf,
        row.WithholdingTaxChf,
    ];

    private readonly record struct Group(int Workers, decimal Days, decimal Gross, decimal Tax);
}
