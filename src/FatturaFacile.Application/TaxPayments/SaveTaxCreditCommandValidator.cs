// <copyright file="SaveTaxCreditCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="SaveTaxCreditCommand"/>.</summary>
public sealed class SaveTaxCreditCommandValidator : AbstractValidator<SaveTaxCreditCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveTaxCreditCommandValidator"/> class.</summary>
    public SaveTaxCreditCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveTaxCreditCommand command, ValidationContext<SaveTaxCreditCommand> context)
    {
        var creating = command.Id is null;
        TaxPaymentChecks.Present(context, "tax_code", command.TaxCode, creating);
        TaxPaymentChecks.Present(context, "credit_type", command.CreditType, creating);
        TaxPaymentChecks.Present(context, "credit_year", command.CreditYear, creating);
        TaxPaymentChecks.Present(context, "original_amount", command.OriginalAmount, creating);
        TaxPaymentChecks.Text(context, "tax_code", command.TaxCode.Value, 12);
        TaxPaymentChecks.OneOf(context, "credit_type", command.CreditType.Value, TaxCreditTypes.All);
        TaxPaymentChecks.Text(context, "description", command.Description.Value, 160);
        TaxPaymentChecks.Amount(context, "original_amount", command.OriginalAmount.Value, positive: true);
        if (command.CreditYear.Value is < 2000 or > 2100)
        {
            context.AddFailure("credit_year", "The credit year field must be between 2000 and 2100.");
        }

        if (command.ExpiresOn.Value < command.AvailableFrom.Value)
        {
            context.AddFailure("expires_on", "The expires on field must be a date after or equal to available from.");
        }
    }
}
