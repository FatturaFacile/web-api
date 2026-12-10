// <copyright file="CpqQuoteHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// The editable header fields of an interactive quote draft, written together by <see cref="CpqQuote.SetHeader"/>.
/// </summary>
public sealed record CpqQuoteHeader
{
    /// <summary>Gets the jurisdiction (CH, IT or EU).</summary>
    public string Jurisdiction { get; init; } = "IT";

    /// <summary>Gets the locale of the document.</summary>
    public string Locale { get; init; } = "it-IT";

    /// <summary>Gets the customer record, when linked.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the sales representative.</summary>
    public Guid? SalesRepId { get; init; }

    /// <summary>Gets the customer name.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the customer e-mail address.</summary>
    public string? CustomerEmail { get; init; }

    /// <summary>Gets the customer phone number.</summary>
    public string? CustomerPhone { get; init; }

    /// <summary>Gets the billing address as a JSON document.</summary>
    public string? BillingAddress { get; init; }

    /// <summary>Gets the shipping address as a JSON document.</summary>
    public string? ShippingAddress { get; init; }

    /// <summary>Gets the currency (CHF or EUR).</summary>
    public string Currency { get; init; } = "EUR";

    /// <summary>Gets the exchange rate to the company currency.</summary>
    public decimal ExchangeRate { get; init; } = 1m;

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidUntil { get; init; }

    /// <summary>Gets the payment terms.</summary>
    public string? PaymentTerms { get; init; }

    /// <summary>Gets the incoterms.</summary>
    public string? Incoterms { get; init; }

    /// <summary>Gets the cover letter.</summary>
    public string? CoverLetter { get; init; }

    /// <summary>Gets the terms and conditions.</summary>
    public string? TermsAndConditions { get; init; }

    /// <summary>Gets the discount applied to the whole quote, in percent.</summary>
    public decimal HeaderDiscountPercent { get; init; }

    /// <summary>Gets the margin the quote must reach to be sent without approval, in percent.</summary>
    public decimal? MinMarginPercent { get; init; }

    /// <summary>Gets a value indicating whether the accepted proposal converts automatically.</summary>
    public bool AutoConvert { get; init; }

    /// <summary>Gets the automatic conversion target (see <see cref="CpqConversionTargets"/>).</summary>
    public string? AutoConvertTarget { get; init; }

    /// <summary>Gets the signature level (see <see cref="CpqSignatureLevels"/>).</summary>
    public string SignatureLevel { get; init; } = CpqSignatureLevels.SesOtp;
}
