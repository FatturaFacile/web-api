// <copyright file="PreservationAutoSealFrequencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DigitalPreservation;

/// <summary>How often a company wants its batches to be sealed.</summary>
public static class PreservationAutoSealFrequencies
{
    /// <summary>Batches are sealed by hand only.</summary>
    public const string Manual = "manual";

    /// <summary>Every day.</summary>
    public const string Daily = "daily";

    /// <summary>Every week.</summary>
    public const string Weekly = "weekly";

    /// <summary>Every month.</summary>
    public const string Monthly = "monthly";

    /// <summary>Gets every frequency.</summary>
    public static IReadOnlyList<string> All { get; } = [Manual, Daily, Weekly, Monthly];
}
