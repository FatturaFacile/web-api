// <copyright file="SubstituteShiftVolunteerCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>The rules of a substitution.</summary>
public sealed class SubstituteShiftVolunteerCommandValidator : AbstractValidator<SubstituteShiftVolunteerCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubstituteShiftVolunteerCommandValidator"/> class.</summary>
    public SubstituteShiftVolunteerCommandValidator()
    {
        _ = RuleFor(x => x.VolunteerId).NotNull().OverridePropertyName("volunteer_id");
    }
}
