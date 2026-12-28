// <copyright file="CreateCustomsImportBillCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Validates <see cref="CreateCustomsImportBillCommand"/>.</summary>
public sealed class CreateCustomsImportBillCommandValidator : AbstractValidator<CreateCustomsImportBillCommand>
{
    private const decimal Highest = 9_999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="CreateCustomsImportBillCommandValidator"/> class.</summary>
    public CreateCustomsImportBillCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.BillNumber.Value))
            {
                CustomsChecks.Required(context, "bill_number");
            }

            CustomsChecks.Text(context, "bill_number", command.BillNumber, 40);
            if (command.BillDate.Value is null)
            {
                CustomsChecks.Required(context, "bill_date");
            }

            if (string.IsNullOrWhiteSpace(command.Currency.Value))
            {
                CustomsChecks.Required(context, "currency");
            }
            else if (command.Currency.Value.Length != 3 || !command.Currency.Value.All(char.IsAsciiLetter))
            {
                context.AddFailure("currency", "The currency field must be 3 letters.");
            }

            CustomsChecks.Text(context, "broker_invoice_reference", command.BrokerInvoiceReference, 50);
            CustomsChecks.Text(context, "notes", command.Notes, 2000);
            foreach (var (field, value) in new[] { ("customs_value", command.CustomsValue.Value), ("duty_amount", command.DutyAmount.Value), ("vat_rate", command.VatRate.Value) })
            {
                if (value is null)
                {
                    CustomsChecks.Required(context, field);
                }
            }

            CustomsChecks.Range(context, "customs_value", command.CustomsValue.Value, 0, Highest);
            CustomsChecks.Range(context, "duty_amount", command.DutyAmount.Value, 0, Highest);
            CustomsChecks.Range(context, "ancillary_costs", command.AncillaryCosts.Value, 0, Highest);
            CustomsChecks.Range(context, "vat_rate", command.VatRate.Value, 0, 100);
            CustomsChecks.Range(context, "import_vat_amount", command.ImportVatAmount.Value, 0, Highest);
        });
    }
}
