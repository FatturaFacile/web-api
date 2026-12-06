// <copyright file="AccrualJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Posts the adjusting entry of an accrual or deferral on its cut-off date (Laravel "AccrualService" and "AccrualClosingService"): a
/// manual journal of two lines, subject to the four-eyes policy, that reverses itself on the day it states. Callers run it inside a
/// transaction.
/// </summary>
/// <param name="manualJournals">The manual journal service.</param>
/// <param name="periods">The fiscal period resolver.</param>
public sealed class AccrualJournalPoster(ManualJournalService manualJournals, FiscalPeriodResolver periods)
{
    /// <summary>
    /// Posts the entry of an accrual: Dr asset / Cr revenue (rateo attivo), Dr expense / Cr liability (rateo passivo), Dr asset /
    /// Cr expense (risconto attivo), Dr revenue / Cr liability (risconto passivo).
    /// </summary>
    /// <param name="accrual">The accrual, not yet linked to its entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry with its lines, posted or waiting for approval.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The fiscal period of the cut-off is missing or closed, or a line is refused.</exception>
    public Task<PostedJournal> PostAsync(Accrual accrual, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accrual);
        return PostCoreAsync(accrual, cancellationToken);
    }

    private static string Truncate(string text, int maxLength) => text.Length <= maxLength ? text : text[..maxLength];

    private async Task<PostedJournal> PostCoreAsync(Accrual accrual, CancellationToken cancellationToken)
    {
        var period = await periods.ForDateAsync(accrual.CutoffDate, cancellationToken).ConfigureAwait(false);
        var description = Truncate(accrual.Description, JournalTypes.LineDescriptionMaxLength);
        var income = new JournalPostingLine { AccountId = accrual.IncomeStatementAccountId, CostCenterId = accrual.CostCenterId, Description = description };
        var balance = new JournalPostingLine { AccountId = accrual.BalanceSheetAccountId, Description = description };
        JournalPostingLine[] lines = AccrualTypes.DebitsIncomeStatement(accrual.AccrualType)
            ? [income with { DebitAmount = accrual.Amount }, balance with { CreditAmount = accrual.Amount }]
            : [balance with { DebitAmount = accrual.Amount }, income with { CreditAmount = accrual.Amount }];
        var journal = new JournalPostingRequest
        {
            FiscalPeriodId = period.Id,
            PostingDate = accrual.CutoffDate,
            DocumentDate = accrual.CutoffDate,
            JournalType = JournalTypes.Adjusting,
            Description = Truncate($"{accrual.Description} ({accrual.AccrualType} at {LedgerDateFormat.Day(accrual.CutoffDate)})", JournalTypes.DescriptionMaxLength),
            SourceDocumentType = JournalTypes.AccrualSource,
            SourceDocumentId = accrual.Id,
            DocumentNumber = accrual.SourceDocumentNumber,
            AutoReverseOn = accrual.ReversalDate,
            Status = JournalStatuses.Posted,
            Lines = lines,
        };
        return await manualJournals.CreateAsync(new ManualJournalRequest(journal, PostToLedgers: []), cancellationToken).ConfigureAwait(false);
    }
}
