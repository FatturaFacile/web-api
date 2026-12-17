// <copyright file="InstrumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>A measuring instrument with its calibration status.</summary>
public sealed record InstrumentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets the manufacturer.</summary>
    public string? Manufacturer { get; init; }

    /// <summary>Gets the location.</summary>
    public string? Location { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the lower end of the range.</summary>
    public decimal? RangeMin { get; init; }

    /// <summary>Gets the upper end of the range.</summary>
    public decimal? RangeMax { get; init; }

    /// <summary>Gets the tolerance.</summary>
    public decimal? Tolerance { get; init; }

    /// <summary>Gets the days between two calibrations.</summary>
    public int CalibrationIntervalDays { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the latest calibration day.</summary>
    public DateOnly? LastCalibratedOn { get; init; }

    /// <summary>Gets the next due day.</summary>
    public DateOnly? NextDueOn { get; init; }

    /// <summary>Gets valid, due_soon, overdue, quarantined or retired.</summary>
    public string CalibrationStatus { get; init; } = string.Empty;
}
