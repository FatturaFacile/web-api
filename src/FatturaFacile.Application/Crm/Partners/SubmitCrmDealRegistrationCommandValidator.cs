// <copyright file="SubmitCrmDealRegistrationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Validates <see cref="SubmitCrmDealRegistrationCommand"/>.</summary>
public sealed class SubmitCrmDealRegistrationCommandValidator : AbstractValidator<SubmitCrmDealRegistrationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitCrmDealRegistrationCommandValidator"/> class.</summary>
    public SubmitCrmDealRegistrationCommandValidator()
    {
        _ = RuleFor(c => c.PartnerId).NotEmpty().OverridePropertyName("partner_id");
        _ = RuleFor(c => c.CustomerName).NotEmpty().MaximumLength(190).OverridePropertyName("customer_name");
        _ = RuleFor(c => c.ExpectedAmount).InclusiveBetween(0, 9_999_999_999_999.99m).OverridePropertyName("expected_amount");
        _ = RuleFor(c => c.Currency).Length(3).OverridePropertyName("currency");
        _ = RuleFor(c => c.ExpiresOn)
            .Must((command, end) => end is null || command.RegisteredOn is null || end >= command.RegisteredOn)
            .OverridePropertyName("expires_on")
            .WithMessage("The end cannot precede the start.");
    }
}
