// <copyright file="RunOaiStoreActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="RunOaiStoreActionCommand"/>.</summary>
public sealed class RunOaiStoreActionCommandValidator : AbstractValidator<RunOaiStoreActionCommand>
{
    private static readonly string[] Outages = ["pem-software-problems", "pem-hardware-problems"];
    private static readonly string[] Amounts = ["cash_payment_amount", "electronic_payment_amount", "discount", "ticket_restaurant_payment_amount"];

    /// <summary>Initializes a new instance of the <see cref="RunOaiStoreActionCommandValidator"/> class.</summary>
    public RunOaiStoreActionCommandValidator()
    {
        _ = RuleFor(c => c.StoreId).NotEmpty().MaximumLength(80).OverridePropertyName("store_id");
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var rules = new OaiBodyRules((path, message) => context.AddFailure(path, message));
            var body = command.Body;
            rules.Text(body, "fiscal_id", "fiscal_id", 40, required: false);
            if (string.Equals(command.Action, OaiStoreActions.EmergencyReport, StringComparison.Ordinal))
            {
                Emergency(body, rules);
            }
            else if (string.Equals(command.Action, OaiStoreActions.OfflineCommunication, StringComparison.Ordinal))
            {
                Period(body, rules, (path, message) => context.AddFailure(path, message));
            }
            else if (string.Equals(command.Action, OaiStoreActions.InactivityCommunication, StringComparison.Ordinal))
            {
                Inactivity(body, rules);
            }
        });
    }

    private static void Emergency(JsonObject body, OaiBodyRules rules)
    {
        _ = rules.Date(body, "outage_started_at", "outage_started_at", required: true);
        rules.OneOf(body, "reason", "reason", Outages, required: true);
        rules.Text(body, "notes", "notes", 1000, required: false);
    }

    private static void Period(JsonObject body, OaiBodyRules rules, Action<string, string> fail)
    {
        var start = rules.Date(body, "start_at", "start_at", required: true);
        var end = rules.Date(body, "end_at", "end_at", required: true);
        if (start is { } from && end is { } to && to < from)
        {
            fail("end_at", "The end_at field must be a date after or equal to start_at.");
        }
    }

    private static void Inactivity(JsonObject body, OaiBodyRules rules)
    {
        _ = rules.Date(body, "datetime", "datetime", required: true);
        rules.Count(body, "documents_count", "documents_count", required: true);
        rules.Count(body, "ticket_restaurant_quantity", "ticket_restaurant_quantity", required: false);
        foreach (var name in Amounts)
        {
            rules.Text(body, name, name, 40, required: false);
        }

        foreach (var (entry, path) in rules.Rows(body, "entries", "entries", required: true))
        {
            rules.Text(entry, "partial_amount", path + ".partial_amount", 40, required: true);
            rules.Text(entry, "vat_rate_code", path + ".vat_rate_code", 10, required: false);
            rules.Text(entry, "vat_amount", path + ".vat_amount", 40, required: false);
            rules.Text(entry, "ateco_code", path + ".ateco_code", 20, required: false);
            rules.Boolean(entry, "simplified_vat_allocation");
        }
    }
}
