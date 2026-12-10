// <copyright file="IDeviceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// The fields the app sends to register its device, in the PKCE token exchange and in "POST /mobile/devices".
/// </summary>
public interface IDeviceRegistration
{
    /// <summary>Gets the identifier the app generated for the installation.</summary>
    public string? DeviceId { get; }

    /// <summary>Gets the name of the device.</summary>
    public string? DeviceName { get; }

    /// <summary>Gets the platform: ios, android or android_rugged_zebra.</summary>
    public string? Platform { get; }

    /// <summary>Gets the version of the app.</summary>
    public string? AppVersion { get; }

    /// <summary>Gets a value indicating whether the biometric unlock is enrolled.</summary>
    public bool? BiometricEnrolled { get; }

    /// <summary>Gets the push token.</summary>
    public string? PushToken { get; }

    /// <summary>Gets the push provider: fcm or apns.</summary>
    public string? PushProvider { get; }
}
