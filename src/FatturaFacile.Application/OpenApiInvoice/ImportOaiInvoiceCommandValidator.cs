// <copyright file="ImportOaiInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="ImportOaiInvoiceCommand"/>.</summary>
public sealed class ImportOaiInvoiceCommandValidator : AbstractValidator<ImportOaiInvoiceCommand>
{
    private const int MaxInvoice = 7_000_000;

    private static readonly string[] SdiStatuses = ["DELIVERED", "ACCEPTED", "REJECTED", "TERMS_EXPIRED", "NOT_DELIVERED"];

    /// <summary>Initializes a new instance of the <see cref="ImportOaiInvoiceCommandValidator"/> class.</summary>
    public ImportOaiInvoiceCommandValidator()
    {
        _ = RuleFor(c => c.Body).Custom((body, context) =>
        {
            var rules = new OaiBodyRules((path, message) => context.AddFailure(path, message));
            rules.Text(body, "invoice", "invoice", MaxInvoice, required: true);
            if (rules.Section(body, "details", "details") is not { } details)
            {
                return;
            }

            rules.Text(details, "sdi_id", "details.sdi_id", 80, required: false);
            rules.Text(details, "sdi_filename", "details.sdi_filename", 120, required: false);
            rules.OneOf(details, "sdi_status", "details.sdi_status", SdiStatuses, required: false);
            rules.Text(details, "sdi_message", "details.sdi_message", 1000, required: false);
            _ = rules.Date(details, "sdi_update_date", "details.sdi_update_date", required: false);
            rules.Day(details, "invoice_date", "details.invoice_date", required: false);
        });
    }
}
