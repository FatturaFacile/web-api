// <copyright file="CreateOaiEreportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="CreateOaiEreportCommand"/>.</summary>
public sealed class CreateOaiEreportCommandValidator : AbstractValidator<CreateOaiEreportCommand>
{
    private static readonly string[] TypeCodes = ["IN", "RE"];
    private static readonly string[] Categories = ["TLB1", "TPS1", "TNT1", "TMA1"];

    /// <summary>Initializes a new instance of the <see cref="CreateOaiEreportCommandValidator"/> class.</summary>
    public CreateOaiEreportCommandValidator()
    {
        _ = RuleFor(c => c.Body).Custom((body, context) =>
        {
            var rules = new OaiBodyRules((path, message) => context.AddFailure(path, message));
            rules.Text(body, "fiscal_id", "fiscal_id", 40, required: true);
            rules.Text(body, "vat_id", "vat_id", 40, required: false);
            rules.OneOf(body, "type_code", "type_code", TypeCodes, required: true);
            rules.Text(body, "document_id", "document_id", 80, required: true);
            rules.Day(body, "issue_date", "issue_date", required: false);
            rules.Text(body, "issue_time", "issue_time", 20, required: false);
            rules.Text(body, "time_zone", "time_zone", 40, required: false);
            if (rules.Section(body, "transaction_report", "transaction_report") is { } transactions)
            {
                Transactions(transactions, rules);
            }

            if (rules.Section(body, "payment_report", "payment_report") is { } payments)
            {
                Payments(payments, rules);
            }
        });
    }

    private static void Transactions(JsonObject report, OaiBodyRules rules)
    {
        rules.Text(report, "period", "transaction_report.period", 30, required: false);
        foreach (var (row, path) in rules.Rows(report, "b2c_transactions", "transaction_report.b2c_transactions", required: false))
        {
            rules.Day(row, "date", path + ".date", required: true);
            rules.OneOf(row, "category", path + ".category", Categories, required: true);
            rules.Number(row, "amount_including_tax", path + ".amount_including_tax");
            rules.Number(row, "amount_excluding_tax", path + ".amount_excluding_tax");
            rules.Number(row, "vat_amount", path + ".vat_amount");
        }

        Documents(report, "b2bi_invoices", "transaction_report.b2bi_invoices", rules);
    }

    private static void Payments(JsonObject report, OaiBodyRules rules)
    {
        rules.Text(report, "period", "payment_report.period", 30, required: false);
        Documents(report, "b2bi_payments", "payment_report.b2bi_payments", rules);
        foreach (var (row, path) in rules.Rows(report, "b2c_payments", "payment_report.b2c_payments", required: false))
        {
            rules.Day(row, "date", path + ".date", required: true);
            rules.Number(row, "amount", path + ".amount");
            rules.Number(row, "vat_amount", path + ".vat_amount");
        }
    }

    private static void Documents(JsonObject report, string name, string prefix, OaiBodyRules rules)
    {
        foreach (var (row, path) in rules.Rows(report, name, prefix, required: false))
        {
            rules.Text(row, "document_id", path + ".document_id", 80, required: true);
            rules.Day(row, "issue_date", path + ".issue_date", required: true);
        }
    }
}
