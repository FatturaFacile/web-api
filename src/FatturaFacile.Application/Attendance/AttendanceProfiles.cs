// <copyright file="AttendanceProfiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Reads the labour regime of an employee from the working time profile of human resources, the attendance rules and the defaults of the
/// company, so a company can start punching before it configures anybody.
/// </summary>
/// <param name="profiles">The working time profiles.</param>
/// <param name="extras">The attendance rules of the employees.</param>
/// <param name="employees">The employees.</param>
/// <param name="settings">The attendance configuration.</param>
/// <param name="protector">The protector of the salary.</param>
/// <param name="clock">The clock.</param>
public sealed class AttendanceProfiles(
    IRepository<TimeProfile> profiles,
    IRepository<AttEmployeeProfile> extras,
    IRepository<Employee> employees,
    AttendanceSettings settings,
    ISecretProtector protector,
    TimeProvider clock)
{
    private const int MinutesPerHour = 60;
    private const string Chf = "CHF";

    /// <summary>Reads the regime of an employee.</summary>
    /// <param name="userId">The employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The regime.</returns>
    public async Task<AttRegime> RegimeAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await FindAsync(userId, cancellationToken).ConfigureAwait(false);
        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        return new AttRegime(
            profile?.Jurisdiction ?? setting.DefaultCountryRegime,
            profile?.Mode ?? TimeRecordingMode.Detailed,
            profile?.GeolocationEnabled ?? false,
            profile?.PrivacyNoticeAcknowledgedAt);
    }

    /// <summary>Reads the whole set of labour rules of an employee.</summary>
    /// <param name="userId">The employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    public async Task<AttEmployeeRules> RulesAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await FindAsync(userId, cancellationToken).ConfigureAwait(false);
        var stored = (await extras.ListAsync(p => p.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var employee = (await employees.ListAsync(e => e.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return Build(userId, profile, stored, setting, employee);
    }

    /// <summary>Reads the labour rules of several employees with one query per table.</summary>
    /// <param name="saved">The saved working time profiles of the employees.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules, in the order of the profiles.</returns>
    public Task<IReadOnlyList<AttEmployeeRules>> RulesOfAsync(IReadOnlyList<TimeProfile> saved, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(saved);
        return RulesOfCoreAsync(saved, cancellationToken);
    }

    /// <summary>Records the consent of the employee to the position check at the punch.</summary>
    /// <param name="userId">The employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The regime after the consent.</returns>
    public async Task<AttRegime> AcceptConsentAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var profile = await FindAsync(userId, cancellationToken).ConfigureAwait(false);
        if (profile is null)
        {
            var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
            profile = new TimeProfile
            {
                UserId = userId,
                Jurisdiction = setting.DefaultCountryRegime,
                GeolocationEnabled = true,
                PrivacyNoticeAcknowledgedAt = now,
            };
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profile.GeolocationEnabled = true;
            profile.PrivacyNoticeAcknowledgedAt = now;
            profiles.Update(profile);
        }

        return new AttRegime(profile.Jurisdiction ?? AttJurisdictions.Switzerland, profile.Mode, profile.GeolocationEnabled, profile.PrivacyNoticeAcknowledgedAt);
    }

    private static decimal? ParseSalary(string? protectedValue, ISecretProtector protector) =>
        protectedValue is null ? null : decimal.Parse(protector.Unprotect(protectedValue), NumberStyles.Number, CultureInfo.InvariantCulture);

    private async Task<IReadOnlyList<AttEmployeeRules>> RulesOfCoreAsync(IReadOnlyList<TimeProfile> saved, CancellationToken cancellationToken)
    {
        if (saved.Count == 0)
        {
            return [];
        }

        var people = saved.Select(p => (Guid?)p.UserId).ToList();
        var allExtras = (await extras.ListAsync(p => people.Contains(p.UserId), cancellationToken).ConfigureAwait(false)).GroupBy(p => p.UserId).ToDictionary(g => g.Key, g => g.First());
        var allEmployees = (await employees.ListAsync(e => people.Contains(e.UserId), cancellationToken).ConfigureAwait(false)).Where(e => e.UserId is not null).GroupBy(e => e.UserId!.Value).ToDictionary(g => g.Key, g => g.First());
        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        return [.. saved.Select(p => Build(p.UserId, p, allExtras.GetValueOrDefault(p.UserId), setting, allEmployees.GetValueOrDefault(p.UserId)))];
    }

    private AttEmployeeRules Build(Guid userId, TimeProfile? profile, AttEmployeeProfile? stored, AttSetting setting, Employee? employee)
    {
        var fte = employee is { FteRatio: > 0 } ? employee.FteRatio : 1m;
        var jurisdiction = profile?.Jurisdiction ?? setting.DefaultCountryRegime;
        var mode = profile?.Mode ?? TimeRecordingMode.Detailed;
        var weekly = profile is null
            ? (int)Math.Round(setting.StandardWeeklyMinutes * fte, MidpointRounding.AwayFromZero)
            : (int)Math.Round(profile.WeeklyHours * MinutesPerHour, MidpointRounding.AwayFromZero);
        var daily = profile is null
            ? (int)Math.Round(setting.StandardDailyMinutes * fte, MidpointRounding.AwayFromZero)
            : (int)Math.Round(weekly / (double)Math.Max(1, profile.WorkDaysPerWeek), MidpointRounding.AwayFromZero);
        var salary = ParseSalary(profile?.AnnualGrossSalaryProtected, protector)
            ?? (employee is not null && string.Equals(employee.Currency, Chf, StringComparison.OrdinalIgnoreCase) ? employee.BaseAnnualSalary : null);
        return new AttEmployeeRules(
            userId,
            stored?.Id,
            IsDefault: profile is null && stored is null,
            jurisdiction,
            mode,
            AttRecordingRegimes.FromMode(jurisdiction, mode),
            profile?.Canton,
            weekly,
            daily,
            (profile?.LegalMaxWeeklyHours ?? 45) * MinutesPerHour,
            stored ?? new AttEmployeeProfile { UserId = userId },
            profile?.GeolocationEnabled ?? false,
            profile?.PrivacyNoticeAcknowledgedAt,
            profile?.AgreementDate,
            salary);
    }

    private async Task<TimeProfile?> FindAsync(Guid userId, CancellationToken cancellationToken) =>
        (await profiles.ListAsync(p => p.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
}
