// <copyright file="LedgerCommissionJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Books the accrual entry of an approved commission statement in the general ledger (Laravel "SalesCommissionService::post"):
/// debit the commission expense account, credit the commissions payable account, both set in the commission settings, dated the last
/// day of the statement. The entry goes through <see cref="LedgerSourcePoster"/>, so it is booked once per statement. A statement
/// the ledger cannot take (accounts not configured, period missing, closed or locked) is a refusal that keeps its reason and waits
/// for a retry; it is never an exception.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
public sealed class LedgerCommissionJournalPoster(LedgerSourcePoster poster) : ICommissionJournalPoster
{
    /// <summary>
    /// The refusal when no expense account is configured.
    /// </summary>
    public const string MissingExpenseAccountReason = "Commission posting refused: configure the commission expense account.";

    /// <summary>
    /// The refusal when no payable account is configured.
    /// </summary>
    public const string MissingPayableAccountReason = "Commission posting refused: configure the commissions payable account.";

    private const string RefusedPrefix = "Commission posting refused: ";

    /// <inheritdoc/>
    public Task<CommissionPostingResult> PostAsync(CommissionJournalRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return PostCoreAsync(request, cancellationToken);
    }

    private async Task<CommissionPostingResult> PostCoreAsync(CommissionJournalRequest request, CancellationToken cancellationToken)
    {
        if (request.ExpenseAccountId is not { } expense)
        {
            return CommissionPostingResult.Refuse(MissingExpenseAccountReason);
        }

        if (request.PayableAccountId is not { } payable)
        {
            return CommissionPostingResult.Refuse(MissingPayableAccountReason);
        }

        var label = string.Create(CultureInfo.InvariantCulture, $"Commissions {request.PeriodStart:yyyy-MM-dd} / {request.PostingDate:yyyy-MM-dd}");

        // A negative statement (credit notes above the sales) books the opposite sides.
        var isNegative = request.Amount < 0m;
        var value = Math.Round(Math.Abs(request.Amount), 2, MidpointRounding.AwayFromZero);
        JournalPostingLine[] lines =
        [
            new() { AccountId = expense, DebitAmount = isNegative ? 0m : value, CreditAmount = isNegative ? value : 0m, Currency = request.Currency, Description = "Commission expense" },
            new() { AccountId = payable, DebitAmount = isNegative ? value : 0m, CreditAmount = isNegative ? 0m : value, Currency = request.Currency, Description = "Commissions payable" },
        ];
        try
        {
            var posted = await poster.PostAsync(
                new SourcePosting(JournalTypes.CommissionStatementSource, request.StatementId, request.PostingDate, label, lines, label, SourcePosting.NewEntryNumber("COMMISSION")),
                cancellationToken).ConfigureAwait(false);
            return CommissionPostingResult.Booked(posted.Entry.Id);
        }
        catch (RequestValidationException refused)
        {
            return CommissionPostingResult.Refuse(RefusedPrefix + PostingRefusal.Reason(refused));
        }
        catch (BusinessRuleViolationException refused)
        {
            // No exchange rate for the currency of the statement: the statement waits, the approval stands.
            return CommissionPostingResult.Refuse(RefusedPrefix + refused.Message);
        }
    }
}
