// <copyright file="SaveSelfBillingAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Validates <see cref="SaveSelfBillingAgreementCommand"/>.</summary>
public sealed class SaveSelfBillingAgreementCommandValidator : AbstractValidator<SaveSelfBillingAgreementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveSelfBillingAgreementCommandValidator"/> class.</summary>
    public SaveSelfBillingAgreementCommandValidator()
    {
        _ = RuleFor(c => c.Input).NotNull().SetValidator(new SelfBillingAgreementInputValidator());
    }
}
