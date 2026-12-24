// <copyright file="StoreTaxRavvedimentoCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="StoreTaxRavvedimentoCommand"/>.</summary>
public sealed class StoreTaxRavvedimentoCommandValidator : AbstractValidator<StoreTaxRavvedimentoCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StoreTaxRavvedimentoCommandValidator"/> class.</summary>
    public StoreTaxRavvedimentoCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => TaxRavvedimentoInputValidator.Check(context, command.Input));
    }
}
