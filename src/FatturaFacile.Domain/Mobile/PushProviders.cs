// <copyright file="PushProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Mobile;

/// <summary>
/// The push notification providers of the mobile app.
/// </summary>
public static class PushProviders
{
    /// <summary>Firebase Cloud Messaging.</summary>
    public const string Fcm = "fcm";

    /// <summary>Apple Push Notification service.</summary>
    public const string Apns = "apns";

    /// <summary>Gets every provider.</summary>
    public static IReadOnlyList<string> All { get; } = [Fcm, Apns];

    /// <summary>Gets the provider a platform uses when the app does not name one: APNs for iOS, FCM for the others.</summary>
    /// <param name="platform">The platform of the device.</param>
    /// <returns>The provider.</returns>
    public static string DefaultFor(string platform) =>
        string.Equals(platform, MobilePlatforms.Ios, StringComparison.Ordinal) ? Apns : Fcm;
}
