// <copyright file="LedgerCommissionJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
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

        var label = string.Create(CultureInfo.InvariantCulture, $"Commission statement {request.PeriodStart:yyyy-MM-dd} to {request.PostingDate:yyyy-MM-dd}");
        JournalPostingLine[] lines =
        [
            new() { AccountId = expense, DebitAmount = request.Amount, Currency = request.Currency, Description = label },
            new() { AccountId = payable, CreditAmount = request.Amount, Currency = request.Currency, Description = label },
        ];
        try
        {
            var posted = await poster.PostAsync(
                new SourcePosting(JournalTypes.CommissionStatementSource, request.StatementId, request.PostingDate, label, lines),
                cancellationToken).ConfigureAwait(false);
            return CommissionPostingResult.Booked(posted.Entry.Id);
        }
        catch (RequestValidationException refused)
        {
            return CommissionPostingResult.Refuse("Commission posting refused: " + PostingRefusal.Reason(refused));
        }
    }
}
