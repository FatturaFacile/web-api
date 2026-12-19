// <copyright file="CreateTrainingCourseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Creates a training course that can be assigned to employees.</summary>
public sealed record CreateTrainingCourseCommand : ICommand<TrainingCourseDto>, ITransactionalRequest
{
    /// <summary>Gets the code, unique within the company.</summary>
    public Optional<string?> CourseCode { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the category (safety when left out).</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the provider.</summary>
    public Optional<string?> Provider { get; init; }

    /// <summary>Gets the duration in hours (8 when left out).</summary>
    public Optional<decimal?> DurationHours { get; init; }

    /// <summary>Gets the cost of one participant (0 when left out).</summary>
    public Optional<decimal?> CostPerParticipant { get; init; }

    /// <summary>Gets the months the certificate stays valid (24 when left out).</summary>
    public Optional<int?> ValidityMonths { get; init; }

    /// <summary>Gets a value indicating whether the course is a compliance duty.</summary>
    public Optional<bool?> IsMandatoryCompliance { get; init; }
}
