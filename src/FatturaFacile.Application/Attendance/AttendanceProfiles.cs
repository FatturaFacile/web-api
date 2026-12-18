// <copyright file="AttendanceProfiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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
/// <param name="clock">The clock.</param>
public sealed class AttendanceProfiles(
    IRepository<TimeProfile> profiles,
    IRepository<AttEmployeeProfile> extras,
    IRepository<Employee> employees,
    AttendanceSettings settings,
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
        var fte = employee is { FteRatio: > 0 } ? employee.FteRatio : 1m;
        var jurisdiction = profile?.Jurisdiction ?? setting.DefaultCountryRegime;
        var mode = profile?.Mode ?? TimeRecordingMode.Detailed;
        var weekly = profile is null
            ? (int)Math.Round(setting.StandardWeeklyMinutes * fte, MidpointRounding.AwayFromZero)
            : (int)Math.Round(profile.WeeklyHours * MinutesPerHour, MidpointRounding.AwayFromZero);
        var daily = profile is null
            ? (int)Math.Round(setting.StandardDailyMinutes * fte, MidpointRounding.AwayFromZero)
            : (int)Math.Round(weekly / (double)Math.Max(1, profile.WorkDaysPerWeek), MidpointRounding.AwayFromZero);
        var salary = employee is not null && string.Equals(employee.Currency, Chf, StringComparison.OrdinalIgnoreCase) ? employee.BaseAnnualSalary : (decimal?)null;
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

    private async Task<TimeProfile?> FindAsync(Guid userId, CancellationToken cancellationToken) =>
        (await profiles.ListAsync(p => p.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
}
