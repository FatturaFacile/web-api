// <copyright file="MeasurementLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>A measurement sent for an inspection.</summary>
public sealed record MeasurementLine
{
    /// <summary>Gets the parameter.</summary>
    public Optional<Guid?> ParameterId { get; init; }

    /// <summary>Gets the sampled unit.</summary>
    public Optional<int?> SampleIndex { get; init; }

    /// <summary>Gets the measured value.</summary>
    public Optional<decimal?> MeasuredValue { get; init; }

    /// <summary>Gets a value indicating whether the check passed.</summary>
    public Optional<bool?> Passed { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }
}
