// <copyright file="SaveTaxF24CommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="SaveTaxF24Command"/>.</summary>
public sealed class SaveTaxF24CommandValidator : AbstractValidator<SaveTaxF24Command>
{
    private const int MaxLines = 200;

    /// <summary>Initializes a new instance of the <see cref="SaveTaxF24CommandValidator"/> class.</summary>
    public SaveTaxF24CommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveTaxF24Command command, ValidationContext<SaveTaxF24Command> context)
    {
        var creating = command.Id is null;
        TaxPaymentChecks.OneOf(context, "model_type", command.ModelType, TaxF24ModelTypes.All);
        if (creating && command.PaymentDueDate is null)
        {
            context.AddFailure("payment_due_date", "The payment due date field is required.");
        }

        TaxPaymentChecks.Text(context, "taxpayer_fiscal_code", command.TaxpayerFiscalCode, 16);
        TaxPaymentChecks.Text(context, "vat_number", command.VatNumber, 20);
        TaxPaymentChecks.Text(context, "taxpayer_name", command.TaxpayerName, 100);
        TaxPaymentChecks.OneOf(context, "transmission_channel", command.TransmissionChannel, TaxTransmissionChannels.All);
        if (!command.Lines.HasValue)
        {
            if (creating)
            {
                context.AddFailure("lines", "The lines field is required.");
            }

            return;
        }

        if (command.Lines.Value is not { Count: > 0 and <= MaxLines } lines)
        {
            context.AddFailure("lines", string.Create(CultureInfo.InvariantCulture, $"The lines field must have between 1 and {MaxLines} items."));
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            CheckLine(context, string.Create(CultureInfo.InvariantCulture, $"lines.{index}."), lines[index]);
        }
    }

    private static void CheckLine(ValidationContext<SaveTaxF24Command> context, string path, TaxF24LineInput line)
    {
        TaxPaymentChecks.OneOf(context, path + "section", line.Section, TaxF24Sections.All, required: true);
        TaxPaymentChecks.Text(context, path + "tax_code", line.TaxCode, 12, required: true);
        TaxPaymentChecks.Text(context, path + "entity_code", line.EntityCode, 20);
        TaxPaymentChecks.Text(context, path + "installment", line.Installment, 8);
        TaxPaymentChecks.Text(context, path + "reference_number", line.ReferenceNumber, 20);
        TaxPaymentChecks.Text(context, path + "reference_year", line.ReferenceYear, 4);
        TaxPaymentChecks.Text(context, path + "source", line.Source, 30);
        TaxPaymentChecks.Amount(context, path + "debit_amount", line.DebitAmount);
        TaxPaymentChecks.Amount(context, path + "credit_amount", line.CreditAmount);
    }
}
