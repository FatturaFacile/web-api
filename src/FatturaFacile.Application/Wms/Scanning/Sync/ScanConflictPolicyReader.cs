// <copyright file="ScanConflictPolicyReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// Reads the conflict policy of a device: the one of its scanner profile, else the one of the company, else manual.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="settings">The sync settings.</param>
public sealed class ScanConflictPolicyReader(
    IRepository<ScannerDevice> devices,
    IRepository<ScannerProfile> profiles,
    IRepository<ScanSyncSetting> settings)
{
    /// <summary>Gets the policy.</summary>
    /// <param name="deviceUid">The device, if known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    public async Task<string> ForDeviceAsync(string? deviceUid, CancellationToken cancellationToken)
    {
        var own = deviceUid is not null
            && (await devices.ListAsync(d => d.DeviceUid == deviceUid, cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.ProfileId is { } profileId
                ? (await profiles.GetByIdAsync(profileId, cancellationToken).ConfigureAwait(false))?.ConflictPolicy
                : null;
        return own is { Length: > 0 }
            ? own
            : (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.ConflictPolicy ?? WmsScanConflictPolicies.Manual;
    }
}
