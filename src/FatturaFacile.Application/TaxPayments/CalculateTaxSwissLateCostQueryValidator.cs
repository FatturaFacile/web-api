// <copyright file="CalculateTaxSwissLateCostQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="CalculateTaxSwissLateCostQuery"/>.</summary>
public sealed class CalculateTaxSwissLateCostQueryValidator : AbstractValidator<CalculateTaxSwissLateCostQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateTaxSwissLateCostQueryValidator"/> class.</summary>
    public CalculateTaxSwissLateCostQueryValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(CalculateTaxSwissLateCostQuery query, ValidationContext<CalculateTaxSwissLateCostQuery> context)
    {
        if (query.TaxYear is not (>= 2000 and <= 2100))
        {
            context.AddFailure("tax_year", "The tax year field must be between 2000 and 2100.");
        }

        TaxPaymentChecks.OneOf(context, "authority_level", query.AuthorityLevel, TaxSwissAuthorityLevels.All, required: true);
        TaxPaymentChecks.OneOf(context, "vat_method", query.VatMethod, TaxpayerSwissVatMethods.All);
        if (query.CantonCode is { Length: not 2 })
        {
            context.AddFailure("canton_code", "The canton code field must be 2 characters.");
        }

        if (query.Amount is null)
        {
            context.AddFailure("amount", "The amount field is required.");
        }

        TaxPaymentChecks.Amount(context, "amount", query.Amount, positive: true);
        if (query.DueDate is null)
        {
            context.AddFailure("due_date", "The due date field is required.");
        }

        if (query.PaymentDate is not { } paid)
        {
            context.AddFailure("payment_date", "The payment date field is required.");
        }
        else if (query.DueDate is { } due && paid <= due)
        {
            context.AddFailure("payment_date", "The payment date must be a date after due date.");
        }
    }
}
