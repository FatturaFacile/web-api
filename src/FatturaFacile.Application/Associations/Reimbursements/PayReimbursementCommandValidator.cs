// <copyright file="PayReimbursementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>The rules of a payment.</summary>
public sealed class PayReimbursementCommandValidator : AbstractValidator<PayReimbursementCommand>
{
    private static readonly string[] Methods = ["cash", "bank"];

    /// <summary>Initializes a new instance of the <see cref="PayReimbursementCommandValidator"/> class.</summary>
    public PayReimbursementCommandValidator()
    {
        _ = RuleFor(x => x.PaidOn).NotNull().OverridePropertyName("paid_on");
        _ = RuleFor(x => x.PaymentMethod)
            .Must(v => v is not null && Methods.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected payment method is not valid.")
            .OverridePropertyName("payment_method");
    }
}
