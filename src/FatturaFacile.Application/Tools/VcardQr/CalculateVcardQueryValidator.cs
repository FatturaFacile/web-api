// <copyright file="CalculateVcardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>Validates <see cref="CalculateVcardQuery"/>.</summary>
public sealed class CalculateVcardQueryValidator : AbstractValidator<CalculateVcardQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateVcardQueryValidator"/> class.</summary>
    public CalculateVcardQueryValidator()
    {
        _ = RuleFor(q => q.Input).SetValidator(new VcardInputValidator()).OverridePropertyName("card");
    }
}
