// <copyright file="AddCourseSuspensionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Validates <see cref="AddCourseSuspensionCommand"/>.</summary>
public sealed class AddCourseSuspensionCommandValidator : AbstractValidator<AddCourseSuspensionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddCourseSuspensionCommandValidator"/> class.</summary>
    public AddCourseSuspensionCommandValidator()
    {
        _ = RuleFor(x => x.StartsOn).NotNull().OverridePropertyName("starts_on");
        _ = RuleFor(x => x.EndsOn).NotNull().OverridePropertyName("ends_on");
        _ = RuleFor(x => x.EndsOn).Must((x, v) => v >= x.StartsOn).When(x => x.StartsOn is not null && x.EndsOn is not null).WithMessage("The end must not be before the start.").OverridePropertyName("ends_on");
        _ = RuleFor(x => x.Reason).MaximumLength(500).OverridePropertyName("reason");
    }
}
