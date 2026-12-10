// <copyright file="QuotingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Quoting.Common;

/// <summary>
/// The errors of the quoting module.
/// </summary>
public static class QuotingErrors
{
    /// <summary>The code of an unknown quote.</summary>
    public const string QuoteNotFound = "cpq_quote_not_found";

    /// <summary>The code of a document that is not stored.</summary>
    public const string DocumentNotFound = "cpq_document_not_found";

    /// <summary>The code of a quote without lines.</summary>
    public const string NoLines = "cpq_quote_without_lines";

    /// <summary>The code of a comparison of revisions of different quotes.</summary>
    public const string DifferentQuotes = "cpq_compare_different_quotes";

    /// <summary>The code of a conversion into an invoice of a quote already converted into an order.</summary>
    public const string AlreadyConvertedToOrder = "cpq_already_converted_to_order";

    /// <summary>The code of a conversion into an order of a quote already converted into an invoice.</summary>
    public const string AlreadyConvertedToInvoice = "cpq_already_converted_to_invoice";

    /// <summary>The code of a conversion of a quote that is not accepted.</summary>
    public const string NotAccepted = "cpq_quote_not_accepted";

    /// <summary>The code of a conversion of a quote without a customer record.</summary>
    public const string NoCustomer = "cpq_quote_without_customer";

    /// <summary>The code of a conversion of a quote without a billable line.</summary>
    public const string NothingBillable = "cpq_quote_nothing_billable";

    /// <summary>The code of a down payment outside 0 to 100 percent.</summary>
    public const string InvalidDownPayment = "cpq_invalid_down_payment";

    /// <summary>
    /// Creates the error of an unknown quote.
    /// </summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException Quote() => new(QuoteNotFound, "Quote not found.", parameters: null);

    /// <summary>
    /// Creates the error of a document that is not stored.
    /// </summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException Document() => new(DocumentNotFound, "The document is not available.", parameters: null);

    /// <summary>
    /// Creates the error of a quote without lines.
    /// </summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException WithoutLines() => new(NoLines, "A quote without lines cannot be issued.");

    /// <summary>
    /// Creates the error of a comparison of revisions of different quotes.
    /// </summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException DifferentChains() => new(DifferentQuotes, "Only revisions of the same quote can be compared.");

    /// <summary>
    /// Creates the error of a conversion of a quote already converted into an order.
    /// </summary>
    /// <param name="quoteNumber">The quote number.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ConvertedToOrder(string quoteNumber) =>
        new(AlreadyConvertedToOrder, $"Quote {quoteNumber} was already converted into a sales order.", Parameters(quoteNumber));

    /// <summary>
    /// Creates the error of a conversion of a quote already converted into an invoice.
    /// </summary>
    /// <param name="quoteNumber">The quote number.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ConvertedToInvoice(string quoteNumber) =>
        new(AlreadyConvertedToInvoice, $"Quote {quoteNumber} was already converted into an invoice.", Parameters(quoteNumber));

    /// <summary>
    /// Creates the error of a conversion of a quote that is not accepted.
    /// </summary>
    /// <param name="quoteNumber">The quote number.</param>
    /// <param name="status">The status of the quote.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NotAcceptedYet(string quoteNumber, string status) =>
        new(NotAccepted, $"Quote {quoteNumber} is {status}: only an accepted quote can be converted.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["quote_number"] = quoteNumber, ["status"] = status });

    /// <summary>
    /// Creates the error of a conversion of a quote without a customer record.
    /// </summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException WithoutCustomer() => new(NoCustomer, "The quote has no customer record: link a contact before converting it.");

    /// <summary>
    /// Creates the error of a conversion of a quote without a billable line.
    /// </summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoBillableLine() => new(NothingBillable, "The accepted selection has no billable line.");

    private static Dictionary<string, object?> Parameters(string quoteNumber) => new(StringComparer.Ordinal) { ["quote_number"] = quoteNumber };
}
