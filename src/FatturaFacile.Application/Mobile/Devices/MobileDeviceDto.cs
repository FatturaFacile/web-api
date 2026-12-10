// <copyright file="MobileDeviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// A device of the mobile app (Laravel "MobileDeviceSession" model: the push token is hidden).
/// </summary>
/// <param name="Id">The device session.</param>
/// <param name="TenantId">The company.</param>
/// <param name="UserId">The owner.</param>
/// <param name="DeviceId">The identifier the app generated for the installation.</param>
/// <param name="DeviceName">The name of the device.</param>
/// <param name="Platform">The platform.</param>
/// <param name="PushProvider">The push provider.</param>
/// <param name="AppVersion">The version of the app.</param>
/// <param name="BiometricEnrolled">Whether the biometric unlock is enrolled.</param>
/// <param name="PushApprovalEnabled">Whether the approvals are offered as push actions.</param>
/// <param name="LastActiveAt">When the device was last seen.</param>
/// <param name="IsRevoked">Whether the device was revoked.</param>
/// <param name="RevokedAt">When the device was revoked.</param>
/// <param name="RevokeReason">Why the device was revoked.</param>
/// <param name="WipeRequestedAt">When the wipe of the offline cache was requested.</param>
/// <param name="WipeAcknowledgedAt">When the device confirmed the wipe.</param>
/// <param name="CreatedAt">When the device was first registered.</param>
/// <param name="UpdatedAt">When the device was last changed.</param>
/// <param name="User">The owner, in the administrator listing.</param>
public sealed record MobileDeviceDto(
    Guid Id,
    Guid? TenantId,
    Guid UserId,
    string DeviceId,
    string? DeviceName,
    string Platform,
    string? PushProvider,
    string? AppVersion,
    bool BiometricEnrolled,
    bool PushApprovalEnabled,
    DateTime? LastActiveAt,
    bool IsRevoked,
    DateTime? RevokedAt,
    string? RevokeReason,
    DateTime? WipeRequestedAt,
    DateTime? WipeAcknowledgedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    MobileDeviceUserDto? User = null)
{
    /// <summary>Builds the answer from a device.</summary>
    /// <param name="device">The device.</param>
    /// <param name="user">The owner, to show in the administrator listing.</param>
    /// <returns>The answer.</returns>
    public static MobileDeviceDto From(MobileDeviceSession device, MobileDeviceUserDto? user = null)
    {
        ArgumentNullException.ThrowIfNull(device);
        return new MobileDeviceDto(
            device.Id,
            device.TenantId,
            device.UserId,
            device.DeviceId,
            device.DeviceName,
            device.Platform,
            device.PushProvider,
            device.AppVersion,
            device.BiometricEnrolled,
            device.PushApprovalEnabled,
            device.LastActiveAt,
            device.IsRevoked,
            device.RevokedAt,
            device.RevokeReason,
            device.WipeRequestedAt,
            device.WipeAcknowledgedAt,
            device.CreatedAt,
            device.UpdatedAt,
            user);
    }
}
