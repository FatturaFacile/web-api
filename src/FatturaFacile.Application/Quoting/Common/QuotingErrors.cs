// <copyright file="QuotingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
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

    /// <summary>The code of a revision cut from a quote that is not open, rejected or expired.</summary>
    public const string RevisionNotAllowed = "cpq_revision_not_allowed";

    /// <summary>The code of a revision cut from a revision that is not the latest.</summary>
    public const string NotLatestRevision = "cpq_revision_not_latest";

    /// <summary>The code of a public link that is unknown, expired, closed or superseded.</summary>
    public const string ProposalLinkInvalid = "cpq_proposal_link_invalid";

    /// <summary>The code of a proposal that needs the PIN before it is opened.</summary>
    public const string ProposalPinRequired = "cpq_proposal_pin_required";

    /// <summary>The code of a proposal locked after too many wrong PINs.</summary>
    public const string ProposalLocked = "cpq_proposal_locked";

    /// <summary>The code of a choice on a line the customer cannot change.</summary>
    public const string SelectionLocked = "cpq_selection_locked";

    /// <summary>The code of a signature envelope that does not belong to the proposal.</summary>
    public const string EnvelopeNotFound = "cpq_envelope_not_found";

    /// <summary>The code of a callback of the signature provider that is not authentic.</summary>
    public const string SignatureCallbackRejected = "cpq_signature_callback_rejected";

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

    /// <summary>Creates the error of a revision cut from a quote that cannot be revised.</summary>
    /// <param name="quoteNumber">The quote number.</param>
    /// <param name="status">The status of the quote.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException CannotRevise(string quoteNumber, string status) =>
        new(RevisionNotAllowed, $"Quote {quoteNumber} is {status}: a new revision cannot be created from it.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["quote_number"] = quoteNumber, ["status"] = status });

    /// <summary>Creates the error of a revision cut from a revision that is not the latest.</summary>
    /// <param name="quoteNumber">The quote number.</param>
    /// <param name="latestNumber">The number of the latest revision.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NotLatest(string quoteNumber, string latestNumber) =>
        new(NotLatestRevision, $"Quote {quoteNumber} is not the latest revision ({latestNumber}).", new Dictionary<string, object?>(StringComparer.Ordinal) { ["quote_number"] = quoteNumber, ["latest_number"] = latestNumber });

    /// <summary>Creates the error of a public link that is not valid; it never tells why.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException InvalidLink() => new(ProposalLinkInvalid, "This proposal link is not valid.", parameters: null);

    /// <summary>Creates the error of a proposal that needs the PIN.</summary>
    /// <returns>The error.</returns>
    public static ForbiddenAccessException PinRequired() => new(ProposalPinRequired, "A PIN is required to open this proposal.");

    /// <summary>Creates the error of a proposal locked after too many wrong PINs.</summary>
    /// <param name="retryAfterSeconds">The seconds to wait.</param>
    /// <returns>The error.</returns>
    public static TooManyRequestsException Locked(int retryAfterSeconds) => new(ProposalLocked, "Too many attempts: try again later.", retryAfterSeconds);

    /// <summary>Creates the error of a wrong PIN.</summary>
    /// <returns>The error.</returns>
    public static RequestValidationException WrongPin() => RequestValidationException.ForField("pin", "The PIN is not valid.");

    /// <summary>Creates the error of a choice on a line the customer cannot change.</summary>
    /// <param name="lineId">The line.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException LockedSelection(string lineId) =>
        new(SelectionLocked, $"Line [{lineId}] cannot be changed by the customer.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["line"] = lineId });

    /// <summary>Creates the error of a signature envelope that is not of the proposal.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException Envelope() => new(EnvelopeNotFound, "The signature envelope does not exist.", parameters: null);

    /// <summary>Creates the error of a callback of the provider that is not authentic.</summary>
    /// <returns>The error.</returns>
    public static ForbiddenAccessException CallbackRejected() => new(SignatureCallbackRejected, "The callback is not authentic.");

    private static Dictionary<string, object?> Parameters(string quoteNumber) => new(StringComparer.Ordinal) { ["quote_number"] = quoteNumber };
}
