// <copyright file="SendOaiForeignInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="SendOaiForeignInvoiceCommand"/>. Structured members are forwarded as documented.</summary>
public sealed class SendOaiForeignInvoiceCommandValidator : AbstractValidator<SendOaiForeignInvoiceCommand>
{
    private static readonly string[] Types = ["380", "384", "386", "389", "393", "472", "381", "261", "262", "396", "503"];
    private static readonly string[] WorldwideTypes = ["380", "381"];
    private static readonly string[] Amounts = ["total_amount_excluding_tax", "total_tax_amount", "total_payable_amount"];

    /// <summary>Initializes a new instance of the <see cref="SendOaiForeignInvoiceCommandValidator"/> class.</summary>
    public SendOaiForeignInvoiceCommandValidator()
    {
        _ = RuleFor(c => c.Body).Custom((body, context) =>
        {
            void Fail(string path, string message) => context.AddFailure(path, message);
            var rules = new OaiBodyRules(Fail);
            var values = new OaiReceiptRules(Fail);
            var worldwide = string.Equals(context.InstanceToValidate.Country, OaiCountries.Worldwide, StringComparison.Ordinal);
            rules.Text(body, "document_number", "document_number", 60, required: true);
            rules.Day(body, "issue_date", "issue_date", required: true);
            rules.Text(body, "currency", "currency", 3, required: false);
            rules.OneOf(body, "type", "type", worldwide ? WorldwideTypes : Types, required: false);
            rules.Number(body, "total_amount_including_tax", "total_amount_including_tax");
            foreach (var name in Amounts)
            {
                values.Numeric(body, name, name, minimum: null);
            }

            rules.Day(body, "delivery_date", "delivery_date", required: false);
            if (rules.Section(body, "invoice_period", "invoice_period") is { } period)
            {
                rules.Day(period, "start_date", "invoice_period.start_date", required: true);
                rules.Day(period, "end_date", "invoice_period.end_date", required: true);
            }

            Party(body, "sender", worldwide, rules, Fail);
            Party(body, "recipient", worldwide, rules, Fail);
            _ = rules.Rows(body, "invoice_lines", "invoice_lines", required: true);
            foreach (var (attachment, path) in rules.Rows(body, "attachments", "attachments", required: false))
            {
                rules.Text(attachment, "document", path + ".document", int.MaxValue, required: true);
            }

            rules.Text(body, "local_invoice_id", "local_invoice_id", 40, required: false);
        });
    }

    private static void Party(JsonObject body, string name, bool worldwide, OaiBodyRules rules, Action<string, string> fail)
    {
        if (body[name] is null)
        {
            fail(name, $"The {name} field is required.");
        }
        else if (rules.Section(body, name, name) is { } party)
        {
            rules.Text(party, "name", name + ".name", 255, required: true);
            rules.Text(party, "country", name + ".country", 2, required: worldwide);
        }
    }
}
