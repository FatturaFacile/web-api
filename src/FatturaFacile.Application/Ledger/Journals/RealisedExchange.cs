// <copyright file="RealisedExchange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The realised exchange difference of a receipt or payment (Laravel "PaymentLedgerService"): the open item is closed at the rate
/// of the document, the money side is converted at the rate of the payment day, and what keeps the two apart goes, in the accounting
/// currency, to the realised exchange gain or loss account (the unrealised one when no realised one is set).
/// </summary>
/// <param name="currency">The accounting currency and its exchange rates.</param>
/// <param name="roles">The default posting accounts.</param>
/// <param name="posting">The journal posting service.</param>
public sealed class RealisedExchange(AccountingCurrency currency, LedgerPostingAccounts roles, JournalPostingService posting)
{
    /// <summary>
    /// The rate a document was booked at: its own rate, else the rate of the lines of its journal entry, else 1.
    /// </summary>
    /// <param name="documentRate">The rate stored on the document, if any.</param>
    /// <param name="documentCurrency">The document currency.</param>
    /// <param name="entryId">The journal entry of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Accounting-currency units per document-currency unit.</returns>
    public async Task<decimal> DocumentRateAsync(decimal? documentRate, string documentCurrency, Guid entryId, CancellationToken cancellationToken)
    {
        if (documentRate is > 0m)
        {
            return documentRate.Value;
        }

        var booked = (await posting.LinesOfAsync(entryId, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(l => string.Equals(l.Currency, documentCurrency, StringComparison.OrdinalIgnoreCase));
        return booked is { ExchangeRate: > 0m } ? booked.ExchangeRate : 1m;
    }

    /// <summary>
    /// The rate of the money side: the rate of the payment day. A document in the accounting currency, or a day without a
    /// published rate, uses the rate of the document, so the payment then carries no exchange difference.
    /// </summary>
    /// <param name="documentCurrency">The document currency.</param>
    /// <param name="paidAt">The payment day.</param>
    /// <param name="documentRate">The rate of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Accounting-currency units per document-currency unit.</returns>
    public async Task<decimal> PaymentRateAsync(string documentCurrency, DateOnly paidAt, decimal documentRate, CancellationToken cancellationToken)
    {
        var accounting = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        if (string.Equals(documentCurrency, accounting, StringComparison.OrdinalIgnoreCase))
        {
            return documentRate;
        }

        try
        {
            return await currency.RateOnAsync(documentCurrency, paidAt, cancellationToken).ConfigureAwait(false);
        }
        catch (BusinessRuleViolationException missing) when (string.Equals(missing.Code, InvoiceExchangeRateFreezer.MissingCode, StringComparison.Ordinal))
        {
            return documentRate;
        }
    }

    /// <summary>
    /// Adds the exchange difference line to the lines of a money movement; lines that already balance in the accounting currency
    /// are returned unchanged.
    /// </summary>
    /// <param name="lines">The lines, each with its currency and rate.</param>
    /// <param name="description">The description of the difference line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines, with the difference line when there is a difference.</returns>
    /// <exception cref="RequestValidationException">There is a difference and no exchange gain or loss account is set.</exception>
    public Task<IReadOnlyList<JournalPostingLine>> WithDifferenceAsync(IReadOnlyList<JournalPostingLine> lines, string description, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return WithDifferenceCoreAsync(lines, description, cancellationToken);
    }

    private async Task<IReadOnlyList<JournalPostingLine>> WithDifferenceCoreAsync(IReadOnlyList<JournalPostingLine> lines, string description, CancellationToken cancellationToken)
    {
        var accounting = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var difference = 0m;
        foreach (var line in lines)
        {
            var rate = string.Equals(line.Currency, accounting, StringComparison.OrdinalIgnoreCase) ? 1m : JournalAmounts.Rate(line.ExchangeRate ?? 1m);
            difference += JournalAmounts.Ledger(JournalAmounts.Ledger(line.DebitAmount) * rate);
            difference -= JournalAmounts.Ledger(JournalAmounts.Ledger(line.CreditAmount) * rate);
        }

        if (difference == 0m)
        {
            return lines;
        }

        var isGain = difference > 0m;
        var account = await roles.FindAsync(isGain ? PostingAccountRoles.FxRealisedGain : PostingAccountRoles.FxRealisedLoss, cancellationToken).ConfigureAwait(false)
            ?? await roles.RequireAsync(isGain ? PostingAccountRoles.FxUnrealisedGain : PostingAccountRoles.FxUnrealisedLoss, cancellationToken).ConfigureAwait(false);
        var amount = Math.Abs(difference);
        return
        [
            .. lines,
            new JournalPostingLine
            {
                AccountId = account.Id,
                DebitAmount = isGain ? 0m : amount,
                CreditAmount = isGain ? amount : 0m,
                Currency = accounting,
                ExchangeRate = 1m,
                Description = description,
            },
        ];
    }
}
