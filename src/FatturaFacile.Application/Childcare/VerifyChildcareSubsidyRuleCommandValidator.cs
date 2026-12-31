// <copyright file="VerifyChildcareSubsidyRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="VerifyChildcareSubsidyRuleCommand"/>.</summary>
public sealed class VerifyChildcareSubsidyRuleCommandValidator : AbstractValidator<VerifyChildcareSubsidyRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="VerifyChildcareSubsidyRuleCommandValidator"/> class.</summary>
    public VerifyChildcareSubsidyRuleCommandValidator()
    {
        _ = RuleFor(x => x.SourceReference).NotEmpty().MinimumLength(5).MaximumLength(500);
    }
}
