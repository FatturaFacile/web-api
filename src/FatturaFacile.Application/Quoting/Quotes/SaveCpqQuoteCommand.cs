// <copyright file="SaveCpqQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Creates a quote draft (revision 1) or updates a draft ("POST|PUT /api/v1/cpq/quotes"). A field that is not sent keeps its
/// value; when the sections or the lines are sent they replace the existing ones.
/// </summary>
/// <param name="Id">The draft to update, or <see langword="null"/> to create a quote.</param>
public sealed record SaveCpqQuoteCommand(Guid? Id = null) : ICommand<CpqQuoteDto>, ITransactionalRequest
{
    /// <summary>Gets the jurisdiction (CH, IT or EU).</summary>
    public Optional<string?> Jurisdiction { get; init; }

    /// <summary>Gets the locale.</summary>
    public Optional<string?> Locale { get; init; }

    /// <summary>Gets the customer record.</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the sales representative.</summary>
    public Optional<Guid?> SalesRepId { get; init; }

    /// <summary>Gets the customer name (required when creating).</summary>
    public Optional<string?> CustomerName { get; init; }

    /// <summary>Gets the customer e-mail address.</summary>
    public Optional<string?> CustomerEmail { get; init; }

    /// <summary>Gets the customer phone number.</summary>
    public Optional<string?> CustomerPhone { get; init; }

    /// <summary>Gets the billing address.</summary>
    public Optional<JsonElement?> BillingAddress { get; init; }

    /// <summary>Gets the shipping address.</summary>
    public Optional<JsonElement?> ShippingAddress { get; init; }

    /// <summary>Gets the currency (CHF or EUR).</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the exchange rate.</summary>
    public Optional<decimal?> ExchangeRate { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ValidUntil { get; init; }

    /// <summary>Gets the payment terms.</summary>
    public Optional<string?> PaymentTerms { get; init; }

    /// <summary>Gets the incoterms.</summary>
    public Optional<string?> Incoterms { get; init; }

    /// <summary>Gets the cover letter.</summary>
    public Optional<string?> CoverLetter { get; init; }

    /// <summary>Gets the terms and conditions.</summary>
    public Optional<string?> TermsAndConditions { get; init; }

    /// <summary>Gets the discount of the whole quote in percent.</summary>
    public Optional<decimal?> HeaderDiscountPercent { get; init; }

    /// <summary>Gets the minimum margin in percent.</summary>
    public Optional<decimal?> MinMarginPercent { get; init; }

    /// <summary>Gets a value indicating whether the accepted proposal converts automatically.</summary>
    public Optional<bool?> AutoConvert { get; init; }

    /// <summary>Gets the automatic conversion target.</summary>
    public Optional<string?> AutoConvertTarget { get; init; }

    /// <summary>Gets the signature level.</summary>
    public Optional<string?> SignatureLevel { get; init; }

    /// <summary>Gets the sections.</summary>
    public Optional<IReadOnlyList<CpqSectionInput>?> Sections { get; init; }

    /// <summary>Gets the lines.</summary>
    public Optional<IReadOnlyList<CpqLineInput>?> Lines { get; init; }
}
