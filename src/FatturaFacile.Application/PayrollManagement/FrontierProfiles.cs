// <copyright file="FrontierProfiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// The frontier fiscal profile of an employee: the stored data of the payroll profile, the municipality of residence against
/// the 20 km zone, and the automatic classification with its anomalies.
/// </summary>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="municipalities">The municipalities of the border zone.</param>
/// <param name="years">The nights away of the years.</param>
/// <param name="rules">The rules of the years.</param>
public sealed class FrontierProfiles(
    IRepository<PayrollEmployeeProfile> profiles,
    IRepository<PayrollFrontierMunicipality> municipalities,
    IRepository<PayrollFrontierYear> years,
    IFrontierRulesProvider rules)
{
    /// <summary>Classifies a profile with the facts already loaded.</summary>
    /// <param name="profile">The profile.</param>
    /// <param name="nightsAway">The nights away from home in the year.</param>
    /// <param name="municipality">The municipality of residence, when it is listed.</param>
    /// <param name="frontierRules">The rules of the year.</param>
    /// <returns>The classification.</returns>
    public static FrontierClassification Classify(PayrollEmployeeProfile profile, int nightsAway, PayrollFrontierMunicipality? municipality, FrontierRules frontierRules)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var tariff = string.IsNullOrEmpty(profile.WithholdingTaxCode) ? null : profile.WithholdingTaxCode[..1].ToUpperInvariant();
        return FrontierClassifier.Classify(
            new FrontierEligibilityInput(
                profile.ResidenceCountry,
                profile.WorkCanton,
                profile.SwissPermitType,
                profile.FrontierReturnsDaily,
                nightsAway,
                municipality?.InBorderZone ?? profile.FrontierCommuneInZone,
                profile.FrontierStatusValidFrom,
                profile.FrontierContinuousSince,
                profile.FrontierEmploymentInterrupted,
                profile.FrontierRegime,
                tariff),
            frontierRules);
    }

    /// <summary>Builds the profile of an employee without payroll data.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <returns>An empty profile that is not stored.</returns>
    public static PayrollEmployeeProfile NewProfile(Guid employeeId) => new() { EmployeeId = employeeId };

    /// <summary>Presents a profile.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="profile">The profile.</param>
    /// <param name="municipality">The municipality of residence, when it is listed.</param>
    /// <param name="classification">The classification.</param>
    /// <returns>The profile as returned to clients.</returns>
    public static FrontierProfileDto Present(Employee employee, PayrollEmployeeProfile profile, PayrollFrontierMunicipality? municipality, FrontierClassification classification)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(profile);
        return new FrontierProfileDto
        {
            EmployeeId = employee.Id,
            EmployeeName = employee.FullName,
            WorkCanton = profile.WorkCanton,
            ResidenceCountry = profile.ResidenceCountry,
            ResidenceMunicipalityIstat = profile.FrontierMunicipalityIstat,
            Municipality = Summarize(municipality),
            PermitType = profile.SwissPermitType,
            PermitValidUntil = FormatDay(profile.SwissPermitValidUntil),
            ReturnsDaily = profile.FrontierReturnsDaily,
            Regime = profile.FrontierRegime,
            StatusValidFrom = FormatDay(profile.FrontierStatusValidFrom),
            ContinuousEmploymentSince = FormatDay(profile.FrontierContinuousSince),
            WithholdingTaxCode = profile.WithholdingTaxCode,
            Apply80PercentBasis = profile.FrontierApply80PercentBasis,
            Eligibility = classification,
        };
    }

    /// <summary>Finds the payroll profile of an employee.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile, or <see langword="null"/> when the employee has none.</returns>
    public async Task<PayrollEmployeeProfile?> FindAsync(Guid employeeId, CancellationToken cancellationToken) =>
        (await profiles.ListAsync(p => p.EmployeeId == employeeId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>Finds a municipality; the row of the company wins over the shared one.</summary>
    /// <param name="istat">The ISTAT code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The municipality, or <see langword="null"/> when it is not listed.</returns>
    public async Task<PayrollFrontierMunicipality?> MunicipalityAsync(string? istat, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(istat))
        {
            return null;
        }

        var rows = await municipalities.ListAsync(m => m.IstatCode == istat, cancellationToken).ConfigureAwait(false);
        return rows.OrderBy(m => m.TenantId is null).FirstOrDefault();
    }

    /// <summary>Finds the municipalities of a set of codes; the row of the company wins over the shared one.</summary>
    /// <param name="codes">The ISTAT codes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The municipalities by code.</returns>
    public Task<IReadOnlyDictionary<string, PayrollFrontierMunicipality>> MunicipalitiesAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(codes);
        return MunicipalitiesCoreAsync(codes, cancellationToken);
    }

    /// <summary>Gets the nights away from home of every employee in a year.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nights by employee.</returns>
    public async Task<IReadOnlyDictionary<Guid, int>> NightsAsync(int year, CancellationToken cancellationToken)
    {
        var rows = await years.ListAsync(y => y.Year == year, cancellationToken).ConfigureAwait(false);
        return rows.GroupBy(y => y.EmployeeId).ToDictionary(group => group.Key, group => group.Max(y => y.NightsAway));
    }

    /// <summary>Gets the nights away from home of an employee in a year.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nights, zero when none were recorded.</returns>
    public async Task<int> NightsOfAsync(Guid employeeId, int year, CancellationToken cancellationToken)
    {
        var rows = await years.ListAsync(y => y.EmployeeId == employeeId && y.Year == year, cancellationToken).ConfigureAwait(false);
        return rows.Select(y => y.NightsAway).DefaultIfEmpty(0).Max();
    }

    /// <summary>Classifies a profile, reading the nights away of the year and the municipality.</summary>
    /// <param name="profile">The profile.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="frontierRules">The rules of the year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The classification.</returns>
    public Task<FrontierClassification> ClassifyAsync(PayrollEmployeeProfile profile, int year, FrontierRules frontierRules, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return ClassifyCoreAsync(profile, year, frontierRules, cancellationToken);
    }

    /// <summary>Gets the profile and the regime in force of an employee.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="frontierRules">The rules of the year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile and its classification.</returns>
    public async Task<(PayrollEmployeeProfile Profile, FrontierClassification Classification)> ClassifyEmployeeAsync(Guid employeeId, int year, FrontierRules frontierRules, CancellationToken cancellationToken)
    {
        var profile = await FindAsync(employeeId, cancellationToken).ConfigureAwait(false) ?? NewProfile(employeeId);
        return (profile, await ClassifyCoreAsync(profile, year, frontierRules, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Gets the rules of a year.</summary>
    /// <param name="year">The calendar year.</param>
    /// <returns>The rules.</returns>
    public FrontierRules RulesOf(int year) => rules.ForYear(year);

    private static string? FormatDay(DateOnly? day) => day?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static FrontierMunicipalitySummaryDto? Summarize(PayrollFrontierMunicipality? municipality)
    {
        if (municipality is null)
        {
            return null;
        }

        double? distance = municipality.DistanceKm is { } km ? (double)km : null;
        return new FrontierMunicipalitySummaryDto
        {
            IstatCode = municipality.IstatCode,
            Name = municipality.Name,
            Province = municipality.Province,
            DistanceKm = distance,
            InBorderZone = municipality.InBorderZone,
        };
    }

    private async Task<IReadOnlyDictionary<string, PayrollFrontierMunicipality>> MunicipalitiesCoreAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken)
    {
        var rows = await municipalities.ListAsync(m => codes.Contains(m.IstatCode), cancellationToken).ConfigureAwait(false);
        return rows.GroupBy(m => m.IstatCode, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.OrderBy(m => m.TenantId is null).First(), StringComparer.Ordinal);
    }

    private async Task<FrontierClassification> ClassifyCoreAsync(PayrollEmployeeProfile profile, int year, FrontierRules frontierRules, CancellationToken cancellationToken)
    {
        var nights = await NightsOfAsync(profile.EmployeeId, year, cancellationToken).ConfigureAwait(false);
        var municipality = await MunicipalityAsync(profile.FrontierMunicipalityIstat, cancellationToken).ConfigureAwait(false);
        return Classify(profile, nights, municipality, frontierRules);
    }
}
