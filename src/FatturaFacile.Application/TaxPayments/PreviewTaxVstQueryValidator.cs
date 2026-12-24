// <copyright file="PreviewTaxVstQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="PreviewTaxVstQuery"/>.</summary>
public sealed class PreviewTaxVstQueryValidator : AbstractValidator<PreviewTaxVstQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewTaxVstQueryValidator"/> class.</summary>
    public PreviewTaxVstQueryValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(PreviewTaxVstQuery command, ValidationContext<PreviewTaxVstQuery> context)
    {
        if (command.GrossAmount is null)
        {
            context.AddFailure("gross_amount", "The gross amount field is required.");
        }

        TaxPaymentChecks.Amount(context, "gross_amount", command.GrossAmount);
        if (command.DueDate is null)
        {
            context.AddFailure("due_date", "The due date field is required.");
        }
    }
}
