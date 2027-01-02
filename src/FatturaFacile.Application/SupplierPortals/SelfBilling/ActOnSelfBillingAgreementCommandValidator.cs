// <copyright file="ActOnSelfBillingAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Rejecting, suspending and terminating need a reason.</summary>
public sealed class ActOnSelfBillingAgreementCommandValidator : AbstractValidator<ActOnSelfBillingAgreementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ActOnSelfBillingAgreementCommandValidator"/> class.</summary>
    public ActOnSelfBillingAgreementCommandValidator()
    {
        _ = RuleFor(c => c.Reason).NotEmpty().When(c => string.Equals(c.Step, "reject", StringComparison.Ordinal) || string.Equals(c.Step, "suspend", StringComparison.Ordinal) || string.Equals(c.Step, "terminate", StringComparison.Ordinal));
        _ = RuleFor(c => c.Reason).MaximumLength(2000);
    }
}
