// <copyright file="CreateTaxVstDeclarationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="CreateTaxVstDeclarationCommand"/>.</summary>
public sealed class CreateTaxVstDeclarationCommandValidator : AbstractValidator<CreateTaxVstDeclarationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateTaxVstDeclarationCommandValidator"/> class.</summary>
    public CreateTaxVstDeclarationCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(CreateTaxVstDeclarationCommand command, ValidationContext<CreateTaxVstDeclarationCommand> context)
    {
        TaxPaymentChecks.OneOf(context, "form_code", command.FormCode, TaxVstForms.All, required: true);
        TaxPaymentChecks.OneOf(context, "benefit_type", command.BenefitType, TaxVstBenefitTypes.All);
        TaxPaymentChecks.Text(context, "beneficiary_name", command.BeneficiaryName, 190);
        TaxPaymentChecks.Text(context, "notes", command.Notes, 255);
        if (command.TaxYear is < 1990 or > 2100)
        {
            context.AddFailure("tax_year", "The tax year field must be between 1990 and 2100.");
        }

        if (!string.IsNullOrEmpty(command.BeneficiaryCountry) && (command.BeneficiaryCountry.Length != 2 || !command.BeneficiaryCountry.All(char.IsAsciiLetter)))
        {
            context.AddFailure("beneficiary_country", "The beneficiary country field must be 2 letters.");
        }

        if (command.DueDate is null)
        {
            context.AddFailure("due_date", "The due date field is required.");
        }

        if (command.GrossAmount is null)
        {
            context.AddFailure("gross_amount", "The gross amount field is required.");
        }

        TaxPaymentChecks.Amount(context, "gross_amount", command.GrossAmount, positive: true);
    }
}
