// <copyright file="MobileDeviceListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Mobile;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// The columns of the device listing of the administrators the grid can sort, filter and group by.
/// </summary>
public static class MobileDeviceListing
{
    /// <summary>Gets the columns of the listing.</summary>
    public static GridColumnMap<MobileDeviceSession> Columns { get; } = new GridColumnMap<MobileDeviceSession>()
        .Add("id", d => d.Id)
        .Add("user_id", d => d.UserId)
        .Add("device_id", d => d.DeviceId)
        .Add("device_name", d => d.DeviceName)
        .Add("platform", d => d.Platform)
        .Add("app_version", d => d.AppVersion)
        .Add("biometric_enrolled", d => d.BiometricEnrolled)
        .Add("last_active_at", d => d.LastActiveAt)
        .Add("is_revoked", d => d.IsRevoked)
        .Add("revoked_at", d => d.RevokedAt)
        .Add("revoke_reason", d => d.RevokeReason);
}
