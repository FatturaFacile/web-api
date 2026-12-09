// <copyright file="JoinClassroomCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// Validates <see cref="JoinClassroomCommand"/> (Laravel "JoinClassroomRequest").
/// </summary>
public sealed class JoinClassroomCommandValidator : AbstractValidator<JoinClassroomCommand>
{
    /// <summary>The minimum length of a code.</summary>
    public const int MinimumLength = 4;

    /// <summary>The maximum length of a code.</summary>
    public const int MaximumLength = 12;

    /// <summary>
    /// Initializes a new instance of the <see cref="JoinClassroomCommandValidator"/> class.
    /// </summary>
    public JoinClassroomCommandValidator()
    {
        _ = RuleFor(c => c.JoinCode)
            .Must(code => !string.IsNullOrWhiteSpace(code))
            .WithMessage("The join code field is required.")
            .OverridePropertyName("join_code");
        _ = RuleFor(c => c.JoinCode)
            .Must(code => string.IsNullOrWhiteSpace(code) || code.Length is >= MinimumLength and <= MaximumLength)
            .WithMessage("The join code field must be between 4 and 12 characters.")
            .OverridePropertyName("join_code");
    }
}
