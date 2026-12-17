// <copyright file="InspectionResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>The result of a characteristic.</summary>
public sealed record InspectionResultDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the plan item.</summary>
    public Guid? PlanItemId { get; init; }

    /// <summary>Gets the code.</summary>
    public string CharacteristicCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the characteristic type.</summary>
    public string InspectionType { get; init; } = string.Empty;

    /// <summary>Gets the unit of measure.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the nominal value.</summary>
    public decimal? Nominal { get; init; }

    /// <summary>Gets the lower limit.</summary>
    public decimal? Lsl { get; init; }

    /// <summary>Gets the upper limit.</summary>
    public decimal? Usl { get; init; }

    /// <summary>Gets the warning zone percentage.</summary>
    public decimal WarningMarginPct { get; init; }

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a result is mandatory.</summary>
    public bool IsMandatory { get; init; }

    /// <summary>Gets the accepted defects.</summary>
    public int? MaxDefects { get; init; }

    /// <summary>Gets the order.</summary>
    public int SortOrder { get; init; }

    /// <summary>Gets the measure.</summary>
    public decimal? MeasuredValue { get; init; }

    /// <summary>Gets the number of defects.</summary>
    public int? DefectCount { get; init; }

    /// <summary>Gets the verdict.</summary>
    public string? QualitativeResult { get; init; }

    /// <summary>Gets the outcome.</summary>
    public string? Outcome { get; init; }

    /// <summary>Gets the instrument.</summary>
    public Guid? InstrumentId { get; init; }

    /// <summary>Gets when it was measured.</summary>
    public DateTime? MeasuredAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
