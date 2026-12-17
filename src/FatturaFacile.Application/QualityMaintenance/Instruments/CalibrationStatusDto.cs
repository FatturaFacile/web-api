// <copyright file="CalibrationStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Instruments;

/// <summary>The calibration situation of an instrument of the quality module.</summary>
public sealed record CalibrationStatusDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets the location.</summary>
    public string? Location { get; init; }

    /// <summary>Gets the status of the instrument.</summary>
    public string InstrumentStatus { get; init; } = string.Empty;

    /// <summary>Gets calibrated, due_soon, overdue or out_of_service.</summary>
    public string CalibrationStatus { get; init; } = string.Empty;

    /// <summary>Gets the days until the due date, negative when past.</summary>
    public int? DaysToDue { get; init; }

    /// <summary>Gets the days between two calibrations.</summary>
    public int CalibrationIntervalDays { get; init; }

    /// <summary>Gets the day of the latest calibration.</summary>
    public DateOnly? LastCalibratedOn { get; init; }

    /// <summary>Gets the day the next one is due.</summary>
    public DateOnly? NextDueOn { get; init; }
}
