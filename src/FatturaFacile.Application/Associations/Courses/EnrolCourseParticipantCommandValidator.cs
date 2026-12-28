// <copyright file="EnrolCourseParticipantCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Validates <see cref="EnrolCourseParticipantCommand"/>.</summary>
public sealed class EnrolCourseParticipantCommandValidator : AbstractValidator<EnrolCourseParticipantCommand>
{
    /// <summary>Initializes a new instance of the <see cref="EnrolCourseParticipantCommandValidator"/> class.</summary>
    public EnrolCourseParticipantCommandValidator()
    {
        _ = RuleFor(x => x.MemberId).NotEmpty().OverridePropertyName("member_id");
    }
}
