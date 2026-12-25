// <copyright file="ComputeStatutoryIndicatorsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="ComputeStatutoryIndicatorsCommand"/>.</summary>
public sealed class ComputeStatutoryIndicatorsCommandValidator : AbstractValidator<ComputeStatutoryIndicatorsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ComputeStatutoryIndicatorsCommandValidator"/> class.</summary>
    public ComputeStatutoryIndicatorsCommandValidator()
    {
        _ = RuleFor(c => c.Id).NotEmpty().OverridePropertyName("id").WithMessage("The id field is required.");
        _ = RuleFor(c => c.WhatIf).SetValidator(new WhatIfValidator()).OverridePropertyName(string.Empty);
    }
}
