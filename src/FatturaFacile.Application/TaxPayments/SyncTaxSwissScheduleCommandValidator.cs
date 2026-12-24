// <copyright file="SyncTaxSwissScheduleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="SyncTaxSwissScheduleCommand"/>.</summary>
public sealed class SyncTaxSwissScheduleCommandValidator : AbstractValidator<SyncTaxSwissScheduleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SyncTaxSwissScheduleCommandValidator"/> class.</summary>
    public SyncTaxSwissScheduleCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SyncTaxSwissScheduleCommand command, ValidationContext<SyncTaxSwissScheduleCommand> context)
    {
        if (command.TaxYear is not (>= 2000 and <= 2100))
        {
            context.AddFailure("tax_year", "The tax year field must be between 2000 and 2100.");
        }

        TaxPaymentChecks.OneOf(context, "authority_level", command.AuthorityLevel, TaxSwissAuthorityLevels.All, required: true);
        TaxPaymentChecks.OneOf(context, "vat_method", command.VatMethod, TaxpayerSwissVatMethods.All);
        if (command.CantonCode is { Length: not 2 })
        {
            context.AddFailure("canton_code", "The canton code field must be 2 characters.");
        }

        if (command.YtdProfit is { } profit && Math.Abs(profit) > TaxPaymentChecks.MaxAmount)
        {
            context.AddFailure("ytd_profit", "The ytd profit field is too large.");
        }

        TaxPaymentChecks.Amount(context, "ytd_capital", command.YtdCapital);
        TaxPaymentChecks.Amount(context, "estimated_amount", command.EstimatedAmount);
    }
}
