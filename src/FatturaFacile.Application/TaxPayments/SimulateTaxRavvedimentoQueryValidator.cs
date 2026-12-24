// <copyright file="SimulateTaxRavvedimentoQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="SimulateTaxRavvedimentoQuery"/>.</summary>
public sealed class SimulateTaxRavvedimentoQueryValidator : AbstractValidator<SimulateTaxRavvedimentoQuery>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateTaxRavvedimentoQueryValidator"/> class.</summary>
    public SimulateTaxRavvedimentoQueryValidator()
    {
        _ = RuleFor(c => c).Custom((query, context) => TaxRavvedimentoInputValidator.Check(context, query.Input));
    }
}
