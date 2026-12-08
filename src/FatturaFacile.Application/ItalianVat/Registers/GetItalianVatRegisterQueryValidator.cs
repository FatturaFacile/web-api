// <copyright file="GetItalianVatRegisterQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Validates <see cref="GetItalianVatRegisterQuery"/> (Laravel "RegisterPeriodRequest").
/// </summary>
public sealed class GetItalianVatRegisterQueryValidator : AbstractValidator<GetItalianVatRegisterQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetItalianVatRegisterQueryValidator"/> class.
    /// </summary>
    public GetItalianVatRegisterQueryValidator()
    {
        _ = RuleFor(q => q.From).NotNull().WithMessage("The from field is required.").OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The to field is required.")
            .Must((query, to) => query.From is not { } from || to >= from).WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
    }
}
