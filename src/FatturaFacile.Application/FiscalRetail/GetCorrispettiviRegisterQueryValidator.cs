// <copyright file="GetCorrispettiviRegisterQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="GetCorrispettiviRegisterQuery"/>.</summary>
public sealed class GetCorrispettiviRegisterQueryValidator : AbstractValidator<GetCorrispettiviRegisterQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCorrispettiviRegisterQueryValidator"/> class.</summary>
    public GetCorrispettiviRegisterQueryValidator()
    {
        _ = RuleFor(q => q.Year).NotNull().InclusiveBetween(2000, 2100).OverridePropertyName("year");
        _ = RuleFor(q => q.Month).NotNull().InclusiveBetween(1, 12).OverridePropertyName("month");
    }
}
