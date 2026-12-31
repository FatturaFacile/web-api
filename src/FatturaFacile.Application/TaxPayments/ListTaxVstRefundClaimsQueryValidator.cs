// <copyright file="ListTaxVstRefundClaimsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="ListTaxVstRefundClaimsQuery"/>.</summary>
public sealed class ListTaxVstRefundClaimsQueryValidator : AbstractValidator<ListTaxVstRefundClaimsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTaxVstRefundClaimsQueryValidator"/> class.</summary>
    public ListTaxVstRefundClaimsQueryValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(ListTaxVstRefundClaimsQuery command, ValidationContext<ListTaxVstRefundClaimsQuery> context)
    {
        TaxPaymentChecks.OneOf(context, "status", command.Status, TaxVstStatuses.All);
        if (command.TaxYear is < 1990 or > 2100)
        {
            context.AddFailure("tax_year", "The tax year field must be between 1990 and 2100.");
        }
    }
}
