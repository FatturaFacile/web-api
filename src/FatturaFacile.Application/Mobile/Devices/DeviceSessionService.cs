// <copyright file="DeviceSessionService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// The life of the device sessions: registration, revocation and the acknowledgement of the remote wipe (Laravel
/// "DeviceSessionService"). The caller saves the unit of work.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="manifests">The offline cache manifests.</param>
/// <param name="sessions">The server-side sessions of the access tokens.</param>
/// <param name="push">The push service.</param>
/// <param name="clock">The clock.</param>
public sealed class DeviceSessionService(
    IRepository<MobileDeviceSession> devices,
    IRepository<MobileOfflineCacheManifest> manifests,
    IRepository<UserSession> sessions,
    MobilePushService push,
    IDateTimeProvider clock)
{
    /// <summary>The reason recorded when the owner revokes the device.</summary>
    public const string LostOrStolen = "lost_or_stolen";

    /// <summary>The reason recorded when an administrator revokes the device.</summary>
    public const string AdminRevoked = "admin_revoked";

    /// <summary>
    /// Registers a device, or reactivates it after a fresh authentication: a previous revocation is lifted.
    /// </summary>
    /// <param name="userId">The owner.</param>
    /// <param name="data">The fields the app sent.</param>
    /// <param name="userSessionId">The server-side session of the access token the device uses, when known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The device, not yet saved.</returns>
    public Task<MobileDeviceSession> RegisterAsync(Guid userId, IDeviceRegistration data, Guid? userSessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        return RegisterCoreAsync(userId, data, userSessionId, cancellationToken);
    }

    /// <summary>
    /// Revokes a device: access is cut immediately and the local cache must be wiped on the next contact.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <param name="reason">Why the device is revoked.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the silent wipe push was attempted.</returns>
    public Task RevokeAsync(MobileDeviceSession device, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(device);
        return RevokeCoreAsync(device, reason, cancellationToken);
    }

    /// <summary>
    /// The device confirmed the local wipe: its session is closed for good and the manifests of its cache are dropped.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    public Task AcknowledgeWipeAsync(MobileDeviceSession device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(device);
        return AcknowledgeWipeCoreAsync(device, cancellationToken);
    }

    private async Task<MobileDeviceSession> RegisterCoreAsync(Guid userId, IDeviceRegistration data, Guid? userSessionId, CancellationToken cancellationToken)
    {
        var deviceId = data.DeviceId!;
        var existing = (await devices.ListAsync(d => d.UserId == userId && d.DeviceId == deviceId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var device = existing ?? new MobileDeviceSession { UserId = userId, DeviceId = deviceId };
        device.DeviceName = data.DeviceName ?? device.DeviceName;
        device.Platform = data.Platform!;
        device.AppVersion = data.AppVersion ?? device.AppVersion;
        device.BiometricEnrolled = data.BiometricEnrolled ?? device.BiometricEnrolled;
        device.LastActiveAt = clock.UtcNow;
        device.Reactivate();
        if (userSessionId is not null)
        {
            device.UserSessionId = userSessionId;
        }

        if (!string.IsNullOrEmpty(data.PushToken))
        {
            device.PushToken = data.PushToken;
            device.PushProvider = data.PushProvider ?? PushProviders.DefaultFor(device.Platform);
        }

        if (existing is null)
        {
            await devices.AddAsync(device, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            devices.Update(device);
        }

        return device;
    }

    private async Task RevokeCoreAsync(MobileDeviceSession device, string reason, CancellationToken cancellationToken)
    {
        device.Revoke(clock.UtcNow, reason);
        devices.Update(device);
        _ = await push.SendWipeAsync(device, cancellationToken).ConfigureAwait(false);
    }

    private async Task AcknowledgeWipeCoreAsync(MobileDeviceSession device, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        device.WipeAcknowledgedAt = now;
        devices.Update(device);
        if (device.UserSessionId is { } sessionId && await sessions.GetByIdAsync(sessionId, cancellationToken).ConfigureAwait(false) is { } session)
        {
            session.Revoke(now);
            sessions.Update(session);
        }

        foreach (var manifest in await manifests.ListAsync(m => m.MobileDeviceSessionId == device.Id, cancellationToken).ConfigureAwait(false))
        {
            manifests.Remove(manifest);
        }
    }
}
