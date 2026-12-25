// <copyright file="ChangeAgreementStatusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates <see cref="ChangeAgreementStatusCommand"/>.</summary>
public sealed class ChangeAgreementStatusCommandValidator : AbstractValidator<ChangeAgreementStatusCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ChangeAgreementStatusCommandValidator"/> class.</summary>
    public ChangeAgreementStatusCommandValidator()
    {
        _ = RuleFor(c => c.Status)
            .Must(s => string.Equals(s, TransferPricingVocabulary.Active, StringComparison.Ordinal) || string.Equals(s, TransferPricingVocabulary.Suspended, StringComparison.Ordinal))
            .OverridePropertyName("status")
            .WithMessage("The selected status is invalid.");
    }
}
