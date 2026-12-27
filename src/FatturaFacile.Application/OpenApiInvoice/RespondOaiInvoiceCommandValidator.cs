// <copyright file="RespondOaiInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="RespondOaiInvoiceCommand"/>.</summary>
public sealed class RespondOaiInvoiceCommandValidator : AbstractValidator<RespondOaiInvoiceCommand>
{
    private static readonly string[] Statuses = ["accepted", "in_process", "partially_accepted", "disputed", "rejected", "payment_sent"];

    private static readonly string[] ReasonCodes =
    [
        "not_recognized", "reference", "legal", "receiver_unknown", "quality", "delivery", "price", "quantity", "item",
        "payment_terms", "not_registered", "financial", "other",
    ];

    /// <summary>Initializes a new instance of the <see cref="RespondOaiInvoiceCommandValidator"/> class.</summary>
    public RespondOaiInvoiceCommandValidator()
    {
        _ = RuleFor(c => c.Body).Custom((body, context) =>
        {
            var rules = new OaiBodyRules((path, message) => context.AddFailure(path, message));
            var given = OaiPayloadFields.ForInvoiceResponse(body);
            rules.OneOf(given, "status", "status", Statuses, required: true);
            rules.OneOf(given, "reason_code", "reason_code", ReasonCodes, required: false);
            rules.Text(given, "reason", "reason", 500, required: false);
            rules.Day(given, "effective_date", "effective_date", required: false);
        });
    }
}
