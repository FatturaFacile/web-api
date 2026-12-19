// <copyright file="TalentErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>The errors of the performance reviews, the training and the certifications.</summary>
public static class TalentErrors
{
    /// <summary>The performance review does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ReviewNotFound() => new("hr_performance_review_not_found", "Performance review not found.", parameters: null);

    /// <summary>The performance review is completed already.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ReviewCompleted() =>
        new("hr_performance_review_completed", "The performance review is completed already.");

    /// <summary>The training record does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TrainingRecordNotFound() => new("hr_training_record_not_found", "Training record not found.", parameters: null);

    /// <summary>The training course of a record does not exist any more.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TrainingCourseNotFound() => new("hr_training_course_not_found", "Training course not found.", parameters: null);

    /// <summary>The training is completed already.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException TrainingCompleted() =>
        new("hr_training_record_completed", "The training is completed already.");

    /// <summary>The course code is taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException CourseCodeExists() =>
        new("hr_training_course_code_exists", "course_code", "Another training course already uses this code.");
}
