// <copyright file="AcceptOwnSelfBillingAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The supplier confirms the acceptance explicitly.</summary>
public sealed class AcceptOwnSelfBillingAgreementCommandValidator : AbstractValidator<AcceptOwnSelfBillingAgreementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AcceptOwnSelfBillingAgreementCommandValidator"/> class.</summary>
    public AcceptOwnSelfBillingAgreementCommandValidator()
    {
        _ = RuleFor(c => c.Accepted).Equal(toCompare: true);
    }
}
