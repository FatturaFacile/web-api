// <copyright file="CreateOaiReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="CreateOaiReceiptCommand"/>.</summary>
public sealed class CreateOaiReceiptCommandValidator : AbstractValidator<CreateOaiReceiptCommand>
{
    private static readonly string[] ReceiptVat = ["4", "5", "10", "22", "2", "6.4", "7", "7.3", "7.5", "7.65", "7.95", "8.3", "8.5", "8.8", "9.5", "12.3", "N1", "N2", "N3", "N4", "N5", "N6"];
    private static readonly string[] EReceiptVat = ["2.00", "4.00", "5.00", "10.00", "22.00", "6.40", "7.00", "7.30", "7.50", "7.65", "7.95", "8.30", "8.50", "8.80", "9.50", "12.30", "N1", "N2", "N3", "N4", "N5", "N6"];
    private static readonly string[] Sale = ["sale"];
    private static readonly string[] Proofs = ["POS", "VR", "ND"];
    private static readonly string[] ItemTypes = ["goods", "service"];
    private static readonly string[] ReceiptAmounts = ["electronic_payment_amount", "ticket_restaurant_payment_amount", "goods_uncollected_amount", "services_uncollected_amount", "discount"];
    private static readonly string[] EReceiptAmounts = ["cash_payment_amount", "electronic_payment_amount", "ticket_restaurant_payment_amount", "services_uncollected_amount", "goods_uncollected_amount", "rounding_up", "rounding_down", "discount"];

    /// <summary>Initializes a new instance of the <see cref="CreateOaiReceiptCommandValidator"/> class.</summary>
    public CreateOaiReceiptCommandValidator()
    {
        _ = RuleFor(c => c.Body).Custom((body, context) =>
        {
            var rules = new OaiBodyRules((path, message) => context.AddFailure(path, message));
            var values = new OaiReceiptRules((path, message) => context.AddFailure(path, message));
            rules.Text(body, "fiscal_id", "fiscal_id", 40, required: true);
            values.Exactly(body, "lottery_code", 8);
            values.Flag(body, "invoice_issuing", "invoice_issuing");
            if (body["ticket_restaurant_quantity"] is not null)
            {
                rules.Count(body, "ticket_restaurant_quantity", "ticket_restaurant_quantity", required: false);
            }

            if (string.Equals(OaiReceiptKinds.FromSegment(context.InstanceToValidate.Segment), OaiReceiptKinds.EReceipt, StringComparison.Ordinal))
            {
                EReceipt(body, rules, values);
            }
            else
            {
                Receipt(body, rules, values, (path, message) => context.AddFailure(path, message));
            }
        });
    }

    private static void Receipt(JsonObject body, OaiBodyRules rules, OaiReceiptRules values, Action<string, string> fail)
    {
        foreach (var (item, path) in rules.Rows(body, "items", "items", required: true))
        {
            values.Positive(item, "quantity", path + ".quantity");
            rules.Text(item, "description", path + ".description", 255, required: true);
            values.Numeric(item, "unit_price", path + ".unit_price", minimum: null, required: true);
            rules.OneOf(item, "vat_rate_code", path + ".vat_rate_code", ReceiptVat, required: true);
            values.Numeric(item, "discount", path + ".discount");
            values.Flag(item, "complimentary", path + ".complimentary");
            rules.Text(item, "sku", path + ".sku", 80, required: false);
        }

        values.Numeric(body, "cash_payment_amount", "cash_payment_amount", required: true);
        foreach (var name in ReceiptAmounts)
        {
            values.Numeric(body, name, name);
        }

        rules.Text(body, "linked_receipt", "linked_receipt", 80, required: false);
        if (body["tags"] is { } tags
            && !(tags is JsonArray { Count: <= 20 } list && list.All(t => t?.GetValueKind() == JsonValueKind.String && t.GetValue<string>().Length <= 60)))
        {
            fail("tags", "The tags field must be a list of at most 20 texts of at most 60 characters.");
        }
    }

    private static void EReceipt(JsonObject body, OaiBodyRules rules, OaiReceiptRules values)
    {
        rules.Text(body, "cashier_id", "cashier_id", 80, required: false);
        rules.Text(body, "store_id", "store_id", 80, required: false);
        rules.Text(body, "cr_id", "cr_id", 80, required: false);
        rules.OneOf(body, "type", "type", Sale, required: false);
        _ = rules.Date(body, "document_date", "document_date", required: false);
        rules.OneOf(body, "proof", "proof", Proofs, required: false);
        foreach (var (item, path) in rules.Rows(body, "items", "items", required: true))
        {
            rules.OneOf(item, "type", path + ".type", ItemTypes, required: false);
            values.Quantity(item, "quantity", path + ".quantity");
            rules.Text(item, "description", path + ".description", 255, required: true);
            values.Money(item, "unit_price", path + ".unit_price", required: true);
            rules.OneOf(item, "vat_rate_code", path + ".vat_rate_code", EReceiptVat, required: false);
            values.Money(item, "discount", path + ".discount");
            values.Money(item, "surcharge", path + ".surcharge");
            values.Flag(item, "simplified_vat_allocation", path + ".simplified_vat_allocation");
            values.Flag(item, "prepaid_or_voucher", path + ".prepaid_or_voucher");
            values.Flag(item, "complimentary", path + ".complimentary");
        }

        foreach (var name in EReceiptAmounts)
        {
            values.Money(body, name, name);
        }

        values.Flag(body, "uncollected_dcr_to_ssn", "uncollected_dcr_to_ssn");
        rules.Text(body, "additional_text", "additional_text", 500, required: false);
        rules.Text(body, "customer_tax_code", "customer_tax_code", 16, required: false);
    }
}
