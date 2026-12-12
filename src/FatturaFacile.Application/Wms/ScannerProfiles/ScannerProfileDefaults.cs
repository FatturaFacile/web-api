// <copyright file="ScannerProfileDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Keeps one default profile per driver: the profile saved as default takes the flag from the others.
/// </summary>
/// <param name="profiles">The profiles.</param>
public sealed class ScannerProfileDefaults(IRepository<ScannerProfile> profiles)
{
    /// <summary>
    /// Takes the default flag away from the other profiles of the driver when the given profile is the default.
    /// </summary>
    /// <param name="profile">The profile that was saved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the other profiles are marked.</returns>
    public Task KeepSingleAsync(ScannerProfile profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return profile.IsDefault ? KeepSingleCoreAsync(profile, cancellationToken) : Task.CompletedTask;
    }

    private async Task KeepSingleCoreAsync(ScannerProfile profile, CancellationToken cancellationToken)
    {
        var driver = profile.VendorDriver;
        var self = profile.Id;
        var others = await profiles.ListAsync(p => p.VendorDriver == driver && p.IsDefault && p.Id != self, cancellationToken).ConfigureAwait(false);
        foreach (var other in others)
        {
            other.ClearDefault();
            profiles.Update(other);
        }
    }
}
