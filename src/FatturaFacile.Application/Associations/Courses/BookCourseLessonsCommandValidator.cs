// <copyright file="BookCourseLessonsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Validates <see cref="BookCourseLessonsCommand"/>.</summary>
public sealed class BookCourseLessonsCommandValidator : AbstractValidator<BookCourseLessonsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="BookCourseLessonsCommandValidator"/> class.</summary>
    public BookCourseLessonsCommandValidator()
    {
        _ = RuleFor(x => x.From).NotNull().OverridePropertyName("from");
        _ = RuleFor(x => x.To).NotNull().OverridePropertyName("to");
        _ = RuleFor(x => x.To)
            .Must((command, to) => to >= command.From && to <= command.From.Value.AddYears(1))
            .When(x => x.From is not null && x.To is not null)
            .WithMessage("The end must not be before the start nor more than one year after it.")
            .OverridePropertyName("to");
    }
}
