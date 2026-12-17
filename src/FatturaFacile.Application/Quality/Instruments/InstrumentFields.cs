// <copyright file="InstrumentFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>The fields of an instrument.</summary>
public abstract record InstrumentFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the serial number.</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the manufacturer.</summary>
    public Optional<string?> Manufacturer { get; init; }

    /// <summary>Gets the location.</summary>
    public Optional<string?> Location { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public Optional<string?> Unit { get; init; }

    /// <summary>Gets the lower end of the range.</summary>
    public Optional<decimal?> RangeMin { get; init; }

    /// <summary>Gets the upper end of the range.</summary>
    public Optional<decimal?> RangeMax { get; init; }

    /// <summary>Gets the tolerance.</summary>
    public Optional<decimal?> Tolerance { get; init; }

    /// <summary>Gets the days between two calibrations.</summary>
    public Optional<int?> CalibrationIntervalDays { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
