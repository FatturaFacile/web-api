// <copyright file="MobilePlatforms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Mobile;

/// <summary>
/// The platforms of the native mobile app (Laravel "config/mobile.php" "platforms").
/// </summary>
public static class MobilePlatforms
{
    /// <summary>Apple iOS.</summary>
    public const string Ios = "ios";

    /// <summary>Android.</summary>
    public const string Android = "android";

    /// <summary>A rugged Zebra Android handheld.</summary>
    public const string AndroidRuggedZebra = "android_rugged_zebra";

    /// <summary>Gets every supported platform.</summary>
    public static IReadOnlyList<string> All { get; } = [Ios, Android, AndroidRuggedZebra];
}
