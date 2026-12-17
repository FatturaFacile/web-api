// <copyright file="SpcSampleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>A subgroup of measurements with its mean and range.</summary>
public sealed record SpcSampleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the characteristic.</summary>
    public Guid CharacteristicId { get; init; }

    /// <summary>Gets the lot.</summary>
    public string? Lot { get; init; }

    /// <summary>Gets the measurements.</summary>
    public IReadOnlyList<decimal> Measurements { get; init; } = [];

    /// <summary>Gets the mean.</summary>
    public decimal Mean { get; init; }

    /// <summary>Gets the range.</summary>
    public decimal Range { get; init; }

    /// <summary>Gets the instrument.</summary>
    public Guid? InstrumentId { get; init; }

    /// <summary>Gets who recorded it.</summary>
    public Guid? RecordedBy { get; init; }

    /// <summary>Gets when it was measured.</summary>
    public DateTime SampledAt { get; init; }

    /// <summary>Gets when it was recorded.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the rules the new point triggers, only when the sample is recorded.</summary>
    public IReadOnlyList<SpcViolationDto>? Violations { get; init; } = [];
}
