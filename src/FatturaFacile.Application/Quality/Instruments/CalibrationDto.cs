// <copyright file="CalibrationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>A calibration with its certificate and result.</summary>
public sealed record CalibrationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the instrument.</summary>
    public Guid InstrumentId { get; init; }

    /// <summary>Gets the result.</summary>
    public string Result { get; init; } = string.Empty;

    /// <summary>Gets the error found.</summary>
    public decimal? AsFoundError { get; init; }

    /// <summary>Gets the error left.</summary>
    public decimal? AsLeftError { get; init; }

    /// <summary>Gets the laboratory.</summary>
    public string? Laboratory { get; init; }

    /// <summary>Gets the expanded uncertainty.</summary>
    public decimal? ExpandedUncertainty { get; init; }

    /// <summary>Gets the coverage factor.</summary>
    public decimal? CoverageFactor { get; init; }

    /// <summary>Gets the reference standard.</summary>
    public string? ReferenceStandard { get; init; }

    /// <summary>Gets the traceability reference.</summary>
    public string? TraceabilityReference { get; init; }

    /// <summary>Gets the decision rule.</summary>
    public string? DecisionRule { get; init; }

    /// <summary>Gets the certificate number.</summary>
    public string? CertificateNumber { get; init; }

    /// <summary>Gets who recorded it.</summary>
    public Guid? PerformedBy { get; init; }

    /// <summary>Gets the raised non-conformity.</summary>
    public Guid? NonconformityId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the calibration day.</summary>
    public DateOnly CalibratedOn { get; init; }

    /// <summary>Gets the next due day.</summary>
    public DateOnly NextDueOn { get; init; }
}
