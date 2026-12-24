// <copyright file="CreateTaxVstRefundClaimCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="CreateTaxVstRefundClaimCommand"/>.</summary>
public sealed class CreateTaxVstRefundClaimCommandValidator : AbstractValidator<CreateTaxVstRefundClaimCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateTaxVstRefundClaimCommandValidator"/> class.</summary>
    public CreateTaxVstRefundClaimCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(CreateTaxVstRefundClaimCommand command, ValidationContext<CreateTaxVstRefundClaimCommand> context)
    {
        if (command.DeclarationId is null)
        {
            if (command.DueDate is null)
            {
                context.AddFailure("due_date", "The due date field is required when declaration id is not present.");
            }

            if (command.GrossIncome is null)
            {
                context.AddFailure("gross_income", "The gross income field is required when declaration id is not present.");
            }
        }

        TaxPaymentChecks.Text(context, "claimant_name", command.ClaimantName, 190);
        TaxPaymentChecks.Text(context, "notes", command.Notes, 255);
        if (command.ClaimYear is < 1990 or > 2100)
        {
            context.AddFailure("claim_year", "The claim year field must be between 1990 and 2100.");
        }

        TaxPaymentChecks.Amount(context, "gross_income", command.GrossIncome, positive: true);
        TaxPaymentChecks.Amount(context, "withheld_amount", command.WithheldAmount);
    }
}
