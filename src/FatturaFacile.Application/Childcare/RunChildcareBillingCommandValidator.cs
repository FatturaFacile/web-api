// <copyright file="RunChildcareBillingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="RunChildcareBillingCommand"/>.</summary>
public sealed class RunChildcareBillingCommandValidator : AbstractValidator<RunChildcareBillingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RunChildcareBillingCommandValidator"/> class.</summary>
    public RunChildcareBillingCommandValidator()
    {
        _ = RuleFor(x => x.Period).Must(period => ChildcareClock.TryParseMonth(period, out _)).WithMessage("The period must have the format yyyy-MM.");
        _ = RuleFor(x => x.Date).NotNull();
    }
}
