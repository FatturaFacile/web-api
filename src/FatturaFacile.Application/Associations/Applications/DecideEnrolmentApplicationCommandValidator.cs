// <copyright file="DecideEnrolmentApplicationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>Validates <see cref="DecideEnrolmentApplicationCommand"/>.</summary>
public sealed class DecideEnrolmentApplicationCommandValidator : AbstractValidator<DecideEnrolmentApplicationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideEnrolmentApplicationCommandValidator"/> class.</summary>
    public DecideEnrolmentApplicationCommandValidator()
    {
        _ = RuleFor(x => x.Reference).MaximumLength(255).OverridePropertyName("reference");
        _ = RuleFor(x => x.Notes).MaximumLength(1000).OverridePropertyName("notes");
    }
}
