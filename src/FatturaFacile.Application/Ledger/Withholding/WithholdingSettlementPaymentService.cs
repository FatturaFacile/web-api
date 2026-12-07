// <copyright file="WithholdingSettlementPaymentService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Pays a withholding settlement (Laravel "WithholdingSettlementService::markPaid"). When a bank account is given and there is tax to
/// pay with the F24 form, the payment entry debits the payables account (where the withheld tax was kept) against the bank
/// account, through the real <see cref="JournalPostingService"/>. The caller runs this in a transaction and saves the changes.
/// </summary>
/// <param name="accounts">The account repository.</param>
/// <param name="postingAccounts">The posting account resolver.</param>
/// <param name="posting">The journal posting service.</param>
/// <param name="periods">The fiscal period resolver.</param>
/// <param name="actor">The acting user.</param>
public sealed class WithholdingSettlementPaymentService(
    IRepository<LedgerAccount> accounts,
    LedgerPostingAccounts postingAccounts,
    JournalPostingService posting,
    FiscalPeriodResolver periods,
    ClosingActor actor)
{
    /// <summary>
    /// Pays a calculated settlement.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="paymentDate">The day of the payment.</param>
    /// <param name="bankAccountId">The bank account of the ledger the payment leaves, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the settlement is marked as paid.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The settlement is not calculated.</exception>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The bank account, the payables account or the period is not valid.</exception>
    public Task PayAsync(WithholdingSettlement settlement, DateOnly paymentDate, Guid? bankAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        return PayCoreAsync(settlement, paymentDate, bankAccountId, cancellationToken);
    }

    private async Task PayCoreAsync(WithholdingSettlement settlement, DateOnly paymentDate, Guid? bankAccountId, CancellationToken cancellationToken)
    {
        if (!string.Equals(settlement.Status, WithholdingSettlementStatuses.Calculated, StringComparison.Ordinal))
        {
            throw WithholdingSettlementErrors.NotCalculatedYet(settlement.Status);
        }

        Guid? journalId = null;
        if (bankAccountId is { } bank)
        {
            if (!await accounts.AnyAsync(a => a.Id == bank, cancellationToken).ConfigureAwait(false))
            {
                throw WithholdingSettlementErrors.Refuse("bank_account_id", "The selected bank account id is invalid.");
            }

            if (settlement.TotalF24 > 0m)
            {
                journalId = await PostPaymentAsync(settlement, paymentDate, bank, cancellationToken).ConfigureAwait(false);
            }
        }

        settlement.MarkPaid(paymentDate, actor.Id, journalId);
    }

    private async Task<Guid> PostPaymentAsync(WithholdingSettlement settlement, DateOnly paymentDate, Guid bankAccount, CancellationToken cancellationToken)
    {
        var payables = await postingAccounts.RequireAsync(PostingAccountRoles.Payables, cancellationToken).ConfigureAwait(false);
        var label = "Withholding settlement payment " + settlement.PeriodLabel;
        var period = await periods.ForDateAsync(paymentDate, cancellationToken).ConfigureAwait(false);
        var posted = await posting.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = paymentDate,
                DocumentDate = paymentDate,
                Description = label,
                SourceDocumentType = JournalTypes.WithholdingSettlementPaymentSource,
                SourceDocumentId = settlement.Id,
                DocumentNumber = settlement.PeriodLabel,
                Lines =
                [
                    new JournalPostingLine { AccountId = payables.Id, DebitAmount = settlement.TotalF24, Currency = settlement.Currency, Description = label },
                    new JournalPostingLine { AccountId = bankAccount, CreditAmount = settlement.TotalF24, Currency = settlement.Currency, Description = label },
                ],
            },
            actor.Id,
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
