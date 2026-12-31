// <copyright file="GetChildcareStaffHoursQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="GetChildcareStaffHoursQuery"/>.</summary>
public sealed class GetChildcareStaffHoursQueryValidator : AbstractValidator<GetChildcareStaffHoursQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetChildcareStaffHoursQueryValidator"/> class.</summary>
    public GetChildcareStaffHoursQueryValidator()
    {
        _ = RuleFor(x => x.Month).Must(month => ChildcareClock.TryParseMonth(month, out _)).WithMessage("The month must have the format yyyy-MM.");
    }
}
