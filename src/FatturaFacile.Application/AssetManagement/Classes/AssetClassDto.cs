// <copyright file="AssetClassDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Classes;

/// <summary>An operational asset class (Laravel "AssetClassResource").</summary>
public sealed record AssetClassDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the criticality.</summary>
    public string Criticality { get; init; } = string.Empty;

    /// <summary>Gets the default interval between two maintenance operations, in days.</summary>
    public int DefaultMaintenanceIntervalDays { get; init; }

    /// <summary>Gets a value indicating whether the assets of the class need a custodian.</summary>
    public bool RequiresCustodian { get; init; }

    /// <summary>Gets a value indicating whether the assets of the class need calibration.</summary>
    public bool RequiresCalibration { get; init; }

    /// <summary>Gets a value indicating whether the class can be chosen.</summary>
    public bool IsActive { get; init; }
}
