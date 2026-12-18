// <copyright file="AttEnforcementModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>How a company handles punches outside its geofences.</summary>
public static class AttEnforcementModes
{
    /// <summary>No position is verified.</summary>
    public const string Disabled = "disabled";

    /// <summary>The position is verified and a miss is only recorded.</summary>
    public const string WarnOnly = "warn_only";

    /// <summary>A punch on site outside every geofence is refused.</summary>
    public const string StrictBlock = "strict_block";

    /// <summary>Gets the modes.</summary>
    public static IReadOnlyList<string> All { get; } = [Disabled, WarnOnly, StrictBlock];
}
