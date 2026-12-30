// <copyright file="AssignCourseInstructorCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Validates <see cref="AssignCourseInstructorCommand"/>.</summary>
public sealed class AssignCourseInstructorCommandValidator : AbstractValidator<AssignCourseInstructorCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignCourseInstructorCommandValidator"/> class.</summary>
    public AssignCourseInstructorCommandValidator()
    {
        _ = RuleFor(x => x.MemberId).NotNull().OverridePropertyName("member_id");
    }
}
