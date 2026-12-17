// <copyright file="InspectionPlanItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>A characteristic sent with a plan.</summary>
public sealed record InspectionPlanItemInput
{
    /// <summary>Gets the code.</summary>
    public string? CharacteristicCode { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the characteristic type.</summary>
    public string? InspectionType { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the nominal value.</summary>
    public decimal? Nominal { get; init; }

    /// <summary>Gets the lower specification limit.</summary>
    public decimal? Lsl { get; init; }

    /// <summary>Gets the upper specification limit.</summary>
    public decimal? Usl { get; init; }

    /// <summary>Gets the warning zone percentage.</summary>
    public decimal? WarningMarginPct { get; init; }

    /// <summary>Gets the severity.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets the type of instrument.</summary>
    public string? InstrumentType { get; init; }

    /// <summary>Gets whether a result is mandatory.</summary>
    public bool? IsMandatory { get; init; }

    /// <summary>Gets the order.</summary>
    public int? SortOrder { get; init; }

    /// <summary>Gets the accepted defects.</summary>
    public int? MaxDefects { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
