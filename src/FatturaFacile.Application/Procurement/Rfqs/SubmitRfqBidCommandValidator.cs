// <copyright file="SubmitRfqBidCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Validates <see cref="SubmitRfqBidCommand"/> (Laravel "SubmitExternalBidRequest").
/// </summary>
public sealed class SubmitRfqBidCommandValidator : AbstractValidator<SubmitRfqBidCommand>
{
    private const int ReferenceMaxLength = 100;
    private const int NotesMaxLength = 4000;
    private const int LineNotesMaxLength = 1000;
    private const int MaxPaymentTermsDays = 365;
    private const int MaxLeadTimeDays = 3650;
    private const decimal MaxPercent = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="SubmitRfqBidCommandValidator"/> class.
    /// </summary>
    public SubmitRfqBidCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Header(command, context);
            Amounts(command, context);
            RfqUploadRules.Check(context, "quote_attachment", command.QuoteAttachment, RfqUploadRules.QuoteExtensions);
            if (command.Lines.Count == 0)
            {
                context.AddFailure("lines", "The lines field is required.");
                return;
            }

            for (var index = 0; index < command.Lines.Count; index++)
            {
                CheckLine(command.Lines[index], "lines." + index.ToString(CultureInfo.InvariantCulture) + ".", context);
            }
        });
    }

    private static void Header(SubmitRfqBidCommand command, ValidationContext<SubmitRfqBidCommand> context)
    {
        if (command.Action is not null
            && !string.Equals(command.Action, SubmitRfqBidCommand.DraftAction, StringComparison.Ordinal)
            && !string.Equals(command.Action, SubmitRfqBidCommand.SubmitAction, StringComparison.Ordinal))
        {
            context.AddFailure("action", "The selected action is invalid.");
        }

        RfqRules.MaxLength(context, "supplier_quote_reference", command.QuoteReference, ReferenceMaxLength);
        RfqRules.Currency(context, "currency_code", command.Currency);
        RfqRules.MaxLength(context, "incoterms", command.Incoterms, RfqRules.IncotermsMaxLength);
        RfqRules.MaxLength(context, "general_notes", command.GeneralNotes, NotesMaxLength);
        if (command.PaymentTermsDays is < 0 or > MaxPaymentTermsDays)
        {
            context.AddFailure("payment_terms_days", $"The payment terms days field must be between 0 and {MaxPaymentTermsDays.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    private static void Amounts(SubmitRfqBidCommand command, ValidationContext<SubmitRfqBidCommand> context)
    {
        if (command.ExchangeRateToRfq is <= 0m)
        {
            context.AddFailure("exchange_rate_to_rfq", "The exchange rate to rfq field must be greater than 0.");
        }

        AtLeastZero(context, "shipping_cost", command.ShippingCost);
        AtLeastZero(context, "insurance_cost", command.InsuranceCost);
        AtLeastZero(context, "other_landed_charges", command.OtherLandedCharges);
        Percent(context, "customs_duty_percent", command.CustomsDutyPercent);
    }

    private static void AtLeastZero(ValidationContext<SubmitRfqBidCommand> context, string field, decimal? value)
    {
        if (value is < 0m)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be at least 0.");
        }
    }

    private static void Percent(ValidationContext<SubmitRfqBidCommand> context, string field, decimal? value)
    {
        if (value is < 0m or > MaxPercent)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be between 0 and 100.");
        }
    }

    private static void CheckLine(RfqBidLineInput line, string prefix, ValidationContext<SubmitRfqBidCommand> context)
    {
        if (line.RfqLineId == Guid.Empty)
        {
            context.AddFailure(prefix + "rfq_line_id", "The rfq line id field must be a valid UUID.");
        }

        if (line.QuotedQuantity is <= 0m)
        {
            context.AddFailure(prefix + "quoted_quantity", "The quoted quantity field must be greater than 0.");
        }

        if (line.UnitPrice is < 0m)
        {
            context.AddFailure(prefix + "unit_price", "The unit price field must be at least 0.");
        }

        if (line.DiscountPercent is < 0m or > MaxPercent)
        {
            context.AddFailure(prefix + "discount_percent", "The discount percent field must be between 0 and 100.");
        }

        if (line.MinimumOrderQuantity is < 0m)
        {
            context.AddFailure(prefix + "minimum_order_quantity", "The minimum order quantity field must be at least 0.");
        }

        if (line.LeadTimeDays is < 0 or > MaxLeadTimeDays)
        {
            context.AddFailure(prefix + "lead_time_days", $"The lead time days field must be between 0 and {MaxLeadTimeDays.ToString(CultureInfo.InvariantCulture)}.");
        }

        if (line.TaxRate is < 0m or > MaxPercent)
        {
            context.AddFailure(prefix + "tax_rate", "The tax rate field must be between 0 and 100.");
        }

        RfqRules.MaxLength(context, prefix + "supplier_notes", line.SupplierNotes, LineNotesMaxLength);
    }
}
