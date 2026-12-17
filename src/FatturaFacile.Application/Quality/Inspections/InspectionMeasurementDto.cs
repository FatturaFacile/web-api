// <copyright file="InspectionMeasurementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>A recorded measurement.</summary>
public sealed record InspectionMeasurementDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parameter.</summary>
    public Guid ParameterId { get; init; }

    /// <summary>Gets the sampled unit.</summary>
    public int SampleIndex { get; init; }

    /// <summary>Gets the measured value.</summary>
    public decimal? MeasuredValue { get; init; }

    /// <summary>Gets a value indicating whether the check passed.</summary>
    public bool? Passed { get; init; }

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }

    /// <summary>Gets the attached file name.</summary>
    public string? AttachmentName { get; init; }

    /// <summary>Gets a value indicating whether a file is attached.</summary>
    public bool HasAttachment { get; init; }
}
