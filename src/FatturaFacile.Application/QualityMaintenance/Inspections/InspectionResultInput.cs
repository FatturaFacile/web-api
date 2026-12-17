// <copyright file="InspectionResultInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>The recorded values of one characteristic.</summary>
public sealed record InspectionResultInput
{
    /// <summary>Gets the characteristic code.</summary>
    public string? CharacteristicCode { get; init; }

    /// <summary>Gets the measure.</summary>
    public decimal? MeasuredValue { get; init; }

    /// <summary>Gets the number of defects.</summary>
    public int? DefectCount { get; init; }

    /// <summary>Gets the verdict.</summary>
    public string? QualitativeResult { get; init; }

    /// <summary>Gets the instrument.</summary>
    public Guid? InstrumentId { get; init; }

    /// <summary>Gets when it was measured.</summary>
    public DateTime? MeasuredAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
