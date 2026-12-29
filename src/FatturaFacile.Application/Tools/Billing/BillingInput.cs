// <copyright file="BillingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.PaymentSlip;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>What was entered for an invoice or a quote.</summary>
public sealed class BillingInput
{
    /// <summary>Gets the company or person that sends the document.</summary>
    public PaymentSlipPartyInput? Sender { get; init; }

    /// <summary>Gets the e-mail address of the sender.</summary>
    public string? SenderEmail { get; init; }

    /// <summary>Gets the phone number of the sender.</summary>
    public string? SenderPhone { get; init; }

    /// <summary>Gets the VAT number of the sender, printed with VAT only.</summary>
    public string? VatNumber { get; init; }

    /// <summary>Gets the IBAN or QR-IBAN the invoice is paid to.</summary>
    public string? Iban { get; init; }

    /// <summary>Gets the customer.</summary>
    public PaymentSlipPartyInput? Customer { get; init; }

    /// <summary>Gets the number of the document.</summary>
    public string? Number { get; init; }

    /// <summary>Gets the date of the document.</summary>
    public DateOnly? Date { get; init; }

    /// <summary>Gets the days of the payment term of an invoice, or of the validity of a quote.</summary>
    public int? TermDays { get; init; }

    /// <summary>Gets the currency, "CHF" or "EUR".</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the language of the document: "it", "de", "fr" or "en".</summary>
    public string? Language { get; init; }

    /// <summary>Gets a value indicating whether VAT is charged.</summary>
    public bool VatEnabled { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<BillingLineInput>? Lines { get; init; }

    /// <summary>Gets the notes printed under the totals.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the payment reference of an invoice; empty derives it from the number.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the day the invoice was paid or the quote accepted, printed as a stamp.</summary>
    public DateOnly? ClosedOn { get; init; }

    /// <summary>Gets the logo as a "data:image/jpeg;base64," address.</summary>
    public string? Logo { get; init; }
}
