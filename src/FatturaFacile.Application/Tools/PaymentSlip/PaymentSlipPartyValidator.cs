// <copyright file="PaymentSlipPartyValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>Validates the lengths of a creditor or payer.</summary>
public sealed class PaymentSlipPartyValidator : AbstractValidator<PaymentSlipPartyInput>
{
    /// <summary>Initializes a new instance of the <see cref="PaymentSlipPartyValidator"/> class.</summary>
    public PaymentSlipPartyValidator()
    {
        _ = RuleFor(p => p.Name).MaximumLength(70).OverridePropertyName("name");
        _ = RuleFor(p => p.Street).MaximumLength(70).OverridePropertyName("street");
        _ = RuleFor(p => p.HouseNumber).MaximumLength(16).OverridePropertyName("house_number");
        _ = RuleFor(p => p.PostalCode).MaximumLength(16).OverridePropertyName("postal_code");
        _ = RuleFor(p => p.Town).MaximumLength(35).OverridePropertyName("town");
        _ = RuleFor(p => p.Country).MaximumLength(2).OverridePropertyName("country");
    }
}
