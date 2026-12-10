// <copyright file="QuoteSnapshotHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// The header of a quote as frozen in a snapshot.
/// </summary>
/// <param name="QuoteNumber">The quote number.</param>
/// <param name="Revision">The revision.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="Locale">The locale.</param>
/// <param name="ExchangeRate">The exchange rate.</param>
/// <param name="CustomerName">The customer name.</param>
/// <param name="BillingAddress">The billing address.</param>
/// <param name="ShippingAddress">The shipping address.</param>
/// <param name="ValidUntil">The last day of validity.</param>
/// <param name="PaymentTerms">The payment terms.</param>
/// <param name="Incoterms">The incoterms.</param>
/// <param name="CoverLetter">The cover letter.</param>
/// <param name="TermsAndConditions">The terms and conditions.</param>
/// <param name="HeaderDiscountPercent">The discount of the whole quote in percent.</param>
/// <param name="SignatureLevel">The signature level.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A snapshot header mirrors the columns of a quote.")]
public sealed record QuoteSnapshotHeader(
    string QuoteNumber,
    int Revision,
    string Currency,
    string Jurisdiction,
    string Locale,
    decimal ExchangeRate,
    string? CustomerName,
    JsonElement? BillingAddress,
    JsonElement? ShippingAddress,
    string? ValidUntil,
    string? PaymentTerms,
    string? Incoterms,
    string? CoverLetter,
    string? TermsAndConditions,
    decimal HeaderDiscountPercent,
    string SignatureLevel);
