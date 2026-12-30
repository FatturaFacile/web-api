// <copyright file="GetChildcareFamilyAttendanceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="GetChildcareFamilyAttendanceQuery"/>.</summary>
public sealed class GetChildcareFamilyAttendanceQueryValidator : AbstractValidator<GetChildcareFamilyAttendanceQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetChildcareFamilyAttendanceQueryValidator"/> class.</summary>
    public GetChildcareFamilyAttendanceQueryValidator()
    {
        _ = RuleFor(x => x.Month)
            .Must(value => ChildcareClock.TryParseMonth(value, out _))
            .WithMessage("The month must have the format yyyy-MM.");
    }
}
