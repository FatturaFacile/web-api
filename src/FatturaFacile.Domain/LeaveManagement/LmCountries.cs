// <copyright file="LmCountries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>The countries a leave rule or a holiday calendar is for.</summary>
public static class LmCountries
{
    /// <summary>Switzerland.</summary>
    public const string Switzerland = "CH";

    /// <summary>Italy.</summary>
    public const string Italy = "IT";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Switzerland, Italy];
}
