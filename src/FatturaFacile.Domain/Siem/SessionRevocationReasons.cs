// <copyright file="SessionRevocationReasons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Siem;

/// <summary>Why a session was revoked.</summary>
public static class SessionRevocationReasons
{
    /// <summary>The owner ended it.</summary>
    public const string User = "user_revoked";

    /// <summary>An administrator ended it.</summary>
    public const string Administrator = "admin_revoked";

    /// <summary>All the devices of a user were disconnected.</summary>
    public const string AllDevices = "all_devices";

    /// <summary>The sign-in was geographically impossible.</summary>
    public const string ImpossibleTravel = "impossible_travel";

    /// <summary>The longest reason.</summary>
    public const int MaxLength = 40;
}
