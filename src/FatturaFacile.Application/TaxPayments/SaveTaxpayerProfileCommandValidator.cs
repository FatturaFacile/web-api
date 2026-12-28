// <copyright file="SaveTaxpayerProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="SaveTaxpayerProfileCommand"/>.</summary>
public sealed class SaveTaxpayerProfileCommandValidator : AbstractValidator<SaveTaxpayerProfileCommand>
{
    private static readonly string[] Countries = ["IT", "CH"];

    /// <summary>Initializes a new instance of the <see cref="SaveTaxpayerProfileCommandValidator"/> class.</summary>
    public SaveTaxpayerProfileCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveTaxpayerProfileCommand command, ValidationContext<SaveTaxpayerProfileCommand> context)
    {
        TaxPaymentChecks.Present(context, "country", command.Country, required: false);
        TaxPaymentChecks.Present(context, "swiss_vat_method", command.SwissVatMethod, required: false);
        TaxPaymentChecks.Present(context, "overdue_tax_rolls_amount", command.OverdueTaxRollsAmount, required: false);
        TaxPaymentChecks.OneOf(context, "country", command.Country.Value, Countries);
        TaxPaymentChecks.OneOf(context, "swiss_vat_method", command.SwissVatMethod.Value, TaxpayerSwissVatMethods.All);
        TaxPaymentChecks.Amount(context, "overdue_tax_rolls_amount", command.OverdueTaxRollsAmount.Value);
        TaxPaymentChecks.Text(context, "fiscal_code", command.FiscalCode.Value, 16);
        TaxPaymentChecks.Text(context, "vat_number", command.VatNumber.Value, 20);
        TaxPaymentChecks.Text(context, "taxpayer_name", command.TaxpayerName.Value, 100);
        if (command.CantonCode.Value is { Length: not 2 })
        {
            context.AddFailure("canton_code", "The canton code field must be 2 characters.");
        }

        TaxPaymentChecks.Text(context, "swiss_uid", command.SwissUid.Value, 20);
        TaxPaymentChecks.Text(context, "debtor_iban", command.DebtorIban.Value, 34);
        TaxPaymentChecks.Text(context, "inps_matricola", command.InpsMatricola.Value, 20);
        TaxPaymentChecks.Text(context, "inps_office_code", command.InpsOfficeCode.Value, 6);
        TaxPaymentChecks.Text(context, "inail_office_code", command.InailOfficeCode.Value, 10);
        TaxPaymentChecks.Text(context, "inail_position", command.InailPosition.Value, 12);
    }
}
