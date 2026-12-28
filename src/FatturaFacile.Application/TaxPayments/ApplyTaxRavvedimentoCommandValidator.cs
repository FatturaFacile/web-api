// <copyright file="ApplyTaxRavvedimentoCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="ApplyTaxRavvedimentoCommand"/>.</summary>
public sealed class ApplyTaxRavvedimentoCommandValidator : AbstractValidator<ApplyTaxRavvedimentoCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApplyTaxRavvedimentoCommandValidator"/> class.</summary>
    public ApplyTaxRavvedimentoCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => TaxRavvedimentoInputValidator.Check(context, command.Input));
    }
}
