// <copyright file="QuoteLifecycleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// The rules that guard the changes of a quote: who may edit it (Laravel "QuotePolicy"), which status moves the state
/// machine allows, and when the lines, the validity and the conversion are locked (Laravel "SaveSalesDocument" and
/// "QuoteLifecycleService"). Violations are reported on the same fields as Laravel does.
/// </summary>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class QuoteLifecycleRules(ITenantCalendar calendar)
{
    private const string QuoteField = "quote";

    /// <summary>
    /// Refuses to update or delete an accepted or invoiced quote (policy "update" and "delete").
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <exception cref="ForbiddenAccessException">The quote is locked.</exception>
    public static void AssertEditable(Quote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        if (QuoteStatus.IsLocked(quote.Status))
        {
            throw new ForbiddenAccessException();
        }
    }

    /// <summary>
    /// Refuses a status change the state machine does not allow.
    /// </summary>
    /// <param name="from">The stored status.</param>
    /// <param name="to">The requested status.</param>
    /// <exception cref="RequestValidationException">The move is not allowed (error on "status").</exception>
    public static void AssertTransition(string from, string to)
    {
        if (!QuoteStatus.Machine.Allows(from, to))
        {
            throw RequestValidationException.ForField("status", $"A document in status {from} cannot move to {to}.");
        }
    }

    /// <summary>
    /// Refuses to approve or reject a quote that is not waiting for approval.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <exception cref="RequestValidationException">The quote is not pending approval (error on "status").</exception>
    public static void AssertPendingApproval(Quote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        if (!string.Equals(quote.Status, QuoteStatus.PendingApproval, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("status", "The quote is not waiting for approval.");
        }
    }

    /// <summary>
    /// Refuses to replace the lines of a quote that is no longer open: the documents downstream point at those lines.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <exception cref="RequestValidationException">The quote is not open (error on "items").</exception>
    public static void AssertLinesReplaceable(Quote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        if (!quote.IsOpen)
        {
            throw RequestValidationException.ForField("items", "The lines of a quote that is no longer open cannot be changed: revise it instead.");
        }
    }

    /// <summary>
    /// Refuses to revise a quote that is not open.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <exception cref="RequestValidationException">The quote is not open (error on "status").</exception>
    public static void AssertRevisable(Quote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        if (!quote.IsOpen)
        {
            throw RequestValidationException.ForField("status", "Only an open quote (draft, pending approval, approved or sent) can be revised.");
        }
    }

    /// <summary>
    /// Refuses to convert a quote that cannot be accepted from its status (pending approval, rejected, expired or
    /// superseded).
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <exception cref="RequestValidationException">The quote is not convertible (error on "quote").</exception>
    public static void AssertConvertible(Quote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        if (!QuoteStatus.Machine.Allows(quote.Status, QuoteStatus.Accepted))
        {
            throw RequestValidationException.ForField(QuoteField, "A rejected or expired quote cannot be converted.");
        }
    }

    /// <summary>
    /// Refuses to sign a quote that was already signed or cannot be accepted from its status.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <exception cref="RequestValidationException">The quote cannot be signed (error on "quote").</exception>
    public static void AssertSignable(Quote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        if (quote.IsSigned)
        {
            throw RequestValidationException.ForField(QuoteField, "This quote has already been signed.");
        }

        if (!QuoteStatus.Machine.Allows(quote.Status, QuoteStatus.Accepted))
        {
            throw RequestValidationException.ForField(QuoteField, "A rejected or expired quote cannot be signed.");
        }
    }

    /// <summary>
    /// Refuses to accept or convert an open quote past its validity date, on the calendar of the company. An accepted
    /// quote stays convertible: the customer accepted it while it was valid.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the quote is within its validity.</returns>
    /// <exception cref="RequestValidationException">The quote is past its validity date (error on "quote").</exception>
    public Task AssertWithinValidityAsync(Quote quote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return AssertWithinValidityCoreAsync(quote, cancellationToken);
    }

    private async Task AssertWithinValidityCoreAsync(Quote quote, CancellationToken cancellationToken)
    {
        if (string.Equals(quote.Status, QuoteStatus.Accepted, StringComparison.Ordinal) || quote.ValidUntil is not { } validUntil)
        {
            return;
        }

        if (validUntil < await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(QuoteField, "The quote is past its validity date: revise it or extend its validity.");
        }
    }
}
