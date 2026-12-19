// <copyright file="TrainingCourseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>A training course.</summary>
public sealed record TrainingCourseDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string CourseCode { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the provider.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the duration in hours.</summary>
    public decimal DurationHours { get; init; }

    /// <summary>Gets the cost of one participant.</summary>
    public decimal CostPerParticipant { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the months the course stays valid.</summary>
    public int? ValidityMonths { get; init; }

    /// <summary>Gets or initializes a value indicating whether the course is a compliance duty.</summary>
    public bool IsMandatoryCompliance { get; init; }

    /// <summary>Gets or initializes a value indicating whether the course can be assigned.</summary>
    public bool IsActive { get; init; }
}
