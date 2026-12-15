// <copyright file="SmartProposalApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>
/// Turns an accepted proposal into bookings and takes them back: the payments of the document (with the bank commission), the ledger
/// entries and, for a foreign currency, the realised exchange difference.
/// </summary>
/// <param name="data">The repositories.</param>
/// <param name="engine">The matching engine, to check that the proposal still fits.</param>
/// <param name="settings">The reconciliation preferences.</param>
/// <param name="banking">The banking services.</param>
/// <param name="poster">The ledger source poster.</param>
/// <param name="journals">The journal entries.</param>
/// <param name="clock">The clock.</param>
public sealed class SmartProposalApplier(
    SmartRepositories data,
    SmartReconciliationEngine engine,
    SmartSettingsReader settings,
    SmartBookingServices banking,
    LedgerSourcePoster poster,
    IRepository<JournalEntry> journals,
    IDateTimeProvider clock)
{
    /// <summary>The ledger source of the exchange difference of a reconciliation.</summary>
    public const string FxSource = "bank_fx_difference";

    private const string FxGainSetting = "fx_realised_gain_account_code";

    private const string FxLossSetting = "fx_realised_loss_account_code";

    /// <summary>Books a pending proposal (not saved).</summary>
    /// <param name="proposalId">The proposal.</param>
    /// <param name="userId">Who accepted it; null for an automatic application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciled line.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The record does not exist.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The proposal cannot be booked.</exception>
    public async Task<BankStatementLine> ApplyAsync(Guid proposalId, Guid? userId, CancellationToken cancellationToken)
    {
        var proposal = await data.Proposals.GetByIdAsync(proposalId, cancellationToken).ConfigureAwait(false)
            ?? throw SmartReconciliationErrors.ProposalNotFound();
        if (!string.Equals(proposal.Status, ReconciliationProposalStatuses.Pending, StringComparison.Ordinal))
        {
            throw SmartReconciliationErrors.NotPending();
        }

        var line = await data.Lines.GetByIdAsync(proposal.BankStatementLineId, cancellationToken).ConfigureAwait(false)
            ?? throw SmartReconciliationErrors.LineNotFound();
        if (line.Reconciled)
        {
            throw SmartReconciliationErrors.LineReconciled();
        }

        var statement = await data.Statements.GetByIdAsync(line.BankStatementId, cancellationToken).ConfigureAwait(false)
            ?? throw SmartReconciliationErrors.StatementNotFound();
        var bank = await banking.BankAccounts.LedgerAccountOfAsync(statement.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? await banking.BankAccounts.DefaultLedgerAccountAsync(cancellationToken).ConfigureAwait(false);
        var booked = await BookAsync(proposal, line, bank, cancellationToken).ConfigureAwait(false);
        var note = string.Create(CultureInfo.InvariantCulture, $"Smart reconciliation: {proposal.Rule} ({proposal.Confidence}%)");
        line.MatchDocument(proposal.DocumentType, proposal.DocumentId, booked, note);
        data.Lines.Update(line);
        if (string.Equals(proposal.Kind, AssessmentKinds.Fx, StringComparison.Ordinal))
        {
            proposal.FxPostingId = await PostFxAsync(proposal, line, bank, cancellationToken).ConfigureAwait(false);
        }

        proposal.Status = ReconciliationProposalStatuses.Applied;
        proposal.AppliedAt = clock.UtcNow;
        proposal.AppliedBy = userId;
        data.Proposals.Update(proposal);
        var others = await data.Proposals.ListAsync(
            p => p.BankStatementLineId == line.Id && p.Id != proposal.Id && p.Status == ReconciliationProposalStatuses.Pending,
            cancellationToken).ConfigureAwait(false);
        foreach (var other in others)
        {
            other.Status = ReconciliationProposalStatuses.Superseded;
            data.Proposals.Update(other);
        }

        await banking.Reconciler.RefreshStatementAsync(statement, cancellationToken).ConfigureAwait(false);
        return line;
    }

    /// <summary>Takes back the reconciliation of a line (not saved): the applied proposal is pending again.</summary>
    /// <param name="lineId">The line.</param>
    /// <param name="today">The day of the reversals.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open line.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The line does not exist.</exception>
    public async Task<BankStatementLine> UnmatchAsync(Guid lineId, DateOnly today, CancellationToken cancellationToken)
    {
        _ = await data.Lines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false) ?? throw SmartReconciliationErrors.LineNotFound();
        var applied = await data.Proposals.ListAsync(
            p => p.BankStatementLineId == lineId && p.Status == ReconciliationProposalStatuses.Applied,
            cancellationToken).ConfigureAwait(false);
        foreach (var proposal in applied)
        {
            if (proposal.FxPostingId is { } source)
            {
                var entries = await journals.ListAsync(
                    e => e.SourceDocumentType == FxSource && e.SourceDocumentId == source && e.JournalType != JournalTypes.Reversing,
                    cancellationToken).ConfigureAwait(false);
                foreach (var entry in entries.Where(e => e.IsPosted))
                {
                    _ = await poster.ReverseAsync(entry.Id, today, "Reconciliation undone", cancellationToken).ConfigureAwait(false);
                }
            }

            proposal.Status = ReconciliationProposalStatuses.Pending;
            proposal.AppliedAt = null;
            proposal.AppliedBy = null;
            proposal.FxPostingId = null;
            data.Proposals.Update(proposal);
        }

        return await banking.Reconciler.UnmatchAsync(lineId, cancellationToken).ConfigureAwait(false);
    }

    private static JournalPostingLine Entry(Guid account, decimal debit, decimal credit, string label, string currency) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = currency, Description = label };

    private static (decimal Net, decimal Other) Split(ReconciliationProposal proposal, BankStatementLine line, decimal open, bool credit)
    {
        if (string.Equals(proposal.Kind, AssessmentKinds.Fx, StringComparison.Ordinal))
        {
            return credit ? (proposal.MatchedAmount - proposal.FeeAmount, proposal.FeeAmount) : (proposal.MatchedAmount, 0m);
        }

        var net = Math.Min(line.Amount, open);
        if (string.Equals(proposal.Kind, AssessmentKinds.Partial, StringComparison.Ordinal))
        {
            return (net, proposal.FeeAmount);
        }

        return (net, open - net);
    }

    private async Task<decimal> BookAsync(ReconciliationProposal proposal, BankStatementLine line, Guid? bank, CancellationToken cancellationToken)
    {
        var tuning = await settings.ReadAsync(cancellationToken).ConfigureAwait(false);
        var credit = string.Equals(proposal.DocumentType, BankingVocabulary.InvoiceMatch, StringComparison.Ordinal);
        if (credit)
        {
            var invoice = await data.Invoices.GetByIdAsync(proposal.DocumentId, cancellationToken).ConfigureAwait(false)
                ?? throw SmartReconciliationErrors.Stale();
            await EnsureStillFitsAsync(proposal, line, invoice.Currency, invoice.OutstandingAmount, tuning, cancellationToken).ConfigureAwait(false);
            var (net, commission) = Split(proposal, line, invoice.OutstandingAmount, credit: true);
            return await banking.Booker.BookSplitAsync(line, invoice, net, commission, bank, cancellationToken).ConfigureAwait(false);
        }

        var passive = await data.PassiveInvoices.GetByIdAsync(proposal.DocumentId, cancellationToken).ConfigureAwait(false)
            ?? throw SmartReconciliationErrors.Stale();
        await EnsureStillFitsAsync(proposal, line, passive.Currency, passive.OpenAmount, tuning, cancellationToken).ConfigureAwait(false);
        var (paid, other) = Split(proposal, line, passive.OpenAmount, credit: false);

        // In another currency the charge of the bank is its own movement; in the same currency a shortfall is a discount.
        var fx = string.Equals(proposal.Kind, AssessmentKinds.Fx, StringComparison.Ordinal);
        return await banking.Booker.BookSplitAsync(line, passive, paid, fx ? 0m : other, fx ? proposal.FeeAmount : 0m, bank, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureStillFitsAsync(ReconciliationProposal proposal, BankStatementLine line, string currency, decimal open, SmartSettings tuning, CancellationToken cancellationToken)
    {
        var rate = await engine.RateAsync(line.Currency, currency, line.BookingDate, cancellationToken).ConfigureAwait(false);
        var now = AmountAssessor.Assess(SmartReconciliationEngine.MovementOf(line), currency, open, rate, tuning);
        if (now is null || !string.Equals(now.Kind, proposal.Kind, StringComparison.Ordinal) || now.MatchedAmount != proposal.MatchedAmount || now.FxDifference != proposal.FxDifference)
        {
            throw SmartReconciliationErrors.Stale();
        }
    }

    private async Task<Guid?> PostFxAsync(ReconciliationProposal proposal, BankStatementLine line, Guid? bank, CancellationToken cancellationToken)
    {
        // The difference is booked in the currency of the bank account, the one its ledger account moves in.
        var gain = proposal.Rate is { } rate && rate > 0m ? Math.Round(proposal.FxDifference / rate, 2, MidpointRounding.AwayFromZero) : 0m;
        if (gain == 0m)
        {
            return null;
        }

        var bankAccount = bank ?? throw TreasuryErrors.BankAccountNotLinked(line.Currency, "proposal");
        var isGain = gain > 0m;
        var counter = await banking.LedgerAccounts.ConfiguredAsync(isGain ? FxGainSetting : FxLossSetting, "proposal", cancellationToken).ConfigureAwait(false);
        var amount = Math.Abs(gain);
        var label = "Exchange difference " + (line.Reference ?? proposal.DocumentNumber);
        var sourceId = Guid.CreateVersion7();
        _ = await poster.PostAsync(
            new SourcePosting(
                FxSource,
                sourceId,
                line.BookingDate,
                label,
                [
                    Entry(isGain ? bankAccount : counter, amount, 0m, label, line.Currency),
                    Entry(isGain ? counter : bankAccount, 0m, amount, label, line.Currency),
                ],
                EntryNumber: SourcePosting.NewEntryNumber("FXD")),
            cancellationToken).ConfigureAwait(false);
        return sourceId;
    }
}
