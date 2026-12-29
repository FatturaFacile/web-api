// <copyright file="PaymentSlipInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>What was entered for a payment slip.</summary>
public sealed class PaymentSlipInput
{
    /// <summary>Gets the creditor.</summary>
    public PaymentSlipPartyInput? Creditor { get; init; }

    /// <summary>Gets the creditor IBAN or QR-IBAN.</summary>
    public string? Iban { get; init; }

    /// <summary>Gets the currency, "CHF" or "EUR".</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the amount; none leaves it open.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the payer; all empty leaves a box to fill in.</summary>
    public PaymentSlipPartyInput? Debtor { get; init; }

    /// <summary>Gets the message.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the reference, a customer or invoice number.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the digits a QR reference is made of when none is entered; the client keeps them per slip.</summary>
    public string? AutoReference { get; init; }

    /// <summary>Gets the language of the slip: "it", "de", "fr" or "en".</summary>
    public string? Language { get; init; }
}
