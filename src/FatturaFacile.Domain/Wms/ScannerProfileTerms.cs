// <copyright file="ScannerProfileTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The changeable terms of a <see cref="ScannerProfile"/>; the structured settings are JSON texts.
/// </summary>
public sealed record ScannerProfileTerms
{
    /// <summary>Gets the code, unique in the company.</summary>
    public required string Code { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the vendor driver, see <see cref="WmsScannerDrivers"/>.</summary>
    public required string VendorDriver { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the intent and SDK settings, a JSON object.</summary>
    public string? ConfigJson { get; init; }

    /// <summary>Gets the enabled symbologies, a JSON array.</summary>
    public string? SymbologiesJson { get; init; }

    /// <summary>Gets the feedback rules per signal, a JSON object.</summary>
    public string? FeedbackRulesJson { get; init; }

    /// <summary>Gets the keyboard wedge settings, a JSON object.</summary>
    public string? WedgeJson { get; init; }

    /// <summary>Gets the offline conflict policy of the profile, see <see cref="WmsScanConflictPolicies"/>.</summary>
    public string? ConflictPolicy { get; init; }

    /// <summary>Gets a value indicating whether devices of the driver get this profile when they have none.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets a value indicating whether the profile is usable.</summary>
    public bool IsActive { get; init; } = true;
}
