// <copyright file="GetChildcareRegisterQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="GetChildcareRegisterQuery"/>.</summary>
public sealed class GetChildcareRegisterQueryValidator : AbstractValidator<GetChildcareRegisterQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetChildcareRegisterQueryValidator"/> class.</summary>
    public GetChildcareRegisterQueryValidator()
    {
        _ = RuleFor(x => x.Month).Must(month => ChildcareClock.TryParseMonth(month, out _)).WithMessage("The month must have the format yyyy-MM.");
    }
}
