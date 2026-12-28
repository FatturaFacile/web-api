// <copyright file="ListTaxVstDeclarationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="ListTaxVstDeclarationsQuery"/>.</summary>
public sealed class ListTaxVstDeclarationsQueryValidator : AbstractValidator<ListTaxVstDeclarationsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTaxVstDeclarationsQueryValidator"/> class.</summary>
    public ListTaxVstDeclarationsQueryValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(ListTaxVstDeclarationsQuery command, ValidationContext<ListTaxVstDeclarationsQuery> context)
    {
        TaxPaymentChecks.OneOf(context, "status", command.Status, TaxVstStatuses.All);
        if (command.TaxYear is < 1990 or > 2100)
        {
            context.AddFailure("tax_year", "The tax year field must be between 1990 and 2100.");
        }
    }
}
