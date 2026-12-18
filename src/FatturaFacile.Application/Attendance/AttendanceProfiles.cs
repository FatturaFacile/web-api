// <copyright file="AttendanceProfiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>The labour regime of the employees and their consent to the position check, on top of the working time profile.</summary>
/// <param name="profiles">The working time profiles.</param>
/// <param name="settings">The company configuration.</param>
/// <param name="clock">The clock.</param>
public sealed class AttendanceProfiles(IRepository<TimeProfile> profiles, AttendanceSettings settings, TimeProvider clock)
{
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
