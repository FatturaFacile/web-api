// <copyright file="RetailTicketPaymentInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of one payment of a retail ticket.</summary>
public sealed class RetailTicketPaymentInputValidator : AbstractValidator<RetailTicketPaymentInput>
{
    /// <summary>Initializes a new instance of the <see cref="RetailTicketPaymentInputValidator"/> class.</summary>
    public RetailTicketPaymentInputValidator()
    {
        _ = RuleFor(p => p.Method).Must(m => m is not null && RetailPaymentMethods.All.Contains(m, StringComparer.Ordinal)).OverridePropertyName("method");
        _ = RuleFor(p => p.Amount).NotNull().GreaterThan(0m).LessThanOrEqualTo(99_999_999m).OverridePropertyName("amount");
        _ = RuleFor(p => p.Reference).MaximumLength(64).OverridePropertyName("reference");
        _ = RuleFor(p => p.Reference)
            .NotEmpty()
            .When(p => p.Method is not null && RetailPaymentMethods.Prepaid.Contains(p.Method, StringComparer.Ordinal))
            .OverridePropertyName("reference");
    }
}
