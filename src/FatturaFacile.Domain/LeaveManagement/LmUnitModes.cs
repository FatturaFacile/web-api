// <copyright file="LmUnitModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>The units a leave balance is kept in.</summary>
public static class LmUnitModes
{
    /// <summary>Days.</summary>
    public const string Days = "days";

    /// <summary>Hours.</summary>
    public const string Hours = "hours";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Days, Hours];
}
