// <copyright file="BankLineReconciler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Reconciles the lines of a bank statement (Laravel "BankReconciliationService"): the automatic run books the lines that name one
/// open invoice and files the rest under the first reconciliation rule that applies; a line can also be matched to an invoice or
/// categorised by hand, and unmatched again. The cash side of the postings is the ledger account of the bank account of the
/// statement, or the default bank account. Nothing is saved; the statement status follows the repositories.Lines.
/// </summary>
/// <param name="repositories">The repositories of the statements, lines, rules and repositories.Invoices.</param>
/// <param name="matcher">The invoice matcher.</param>
/// <param name="payments">The payment booker.</param>
/// <param name="categories">The poster of the categorised repositories.Lines.</param>
/// <param name="bankAccounts">The bank ledger account resolver.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class BankLineReconciler(
    BankingRepositories repositories,
    BankLineMatcher matcher,
    BankLinePaymentBooker payments,
    BankLineCategoryPoster categories,
    IBankLedgerAccountResolver bankAccounts,
    ITenantCalendar calendar)
{
    private const string LineField = "line";

    /// <summary>
    /// Reconciles the open lines of a statement automatically.
    /// </summary>
    /// <param name="statementId">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of lines reconciled by this run.</returns>
    /// <exception cref="EntityNotFoundException">The statement does not exist.</exception>
    public async Task<int> ReconcileStatementAsync(Guid statementId, CancellationToken cancellationToken)
    {
        var statement = await repositories.Statements.GetByIdAsync(statementId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BankStatement), statementId);
        var open = (await repositories.Lines.ListAsync(l => l.BankStatementId == statementId && !l.Reconciled, cancellationToken).ConfigureAwait(false))
            .OrderBy(static l => l.LineNumber)
            .ToList();
        var activeRules = (await repositories.Rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(static r => r.Priority)
            .ThenBy(static r => r.Name, StringComparer.Ordinal)
            .ToList();
        var bank = await LedgerAccountOfAsync(statement, cancellationToken).ConfigureAwait(false);
        var reconciled = 0;
        foreach (var listed in open)
        {
            // The list is untracked and the import still tracks the lines it added: work on the tracked instance.
            var line = await repositories.Lines.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false) ?? listed;
            if (await ReconcileLineAsync(line, activeRules, bank, cancellationToken).ConfigureAwait(false))
            {
                reconciled++;
            }
        }

        await RefreshStatementAsync(statement, cancellationToken).ConfigureAwait(false);
        return reconciled;
    }

    /// <summary>
    /// Matches a line to an invoice by hand.
    /// </summary>
    /// <param name="lineId">The line.</param>
    /// <param name="invoiceId">The customer or supplier invoice.</param>
    /// <param name="handling">The difference handling, one of <see cref="BankingVocabulary.DifferenceHandlings"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matched line.</returns>
    /// <exception cref="EntityNotFoundException">The line or the invoice does not exist.</exception>
    /// <exception cref="RequestValidationException">The line is reconciled already or cannot pay the invoice.</exception>
    public async Task<BankStatementLine> MatchAsync(Guid lineId, Guid invoiceId, string handling, CancellationToken cancellationToken)
    {
        var line = await RequireOpenLineAsync(lineId, cancellationToken).ConfigureAwait(false);
        var statement = await repositories.Statements.GetByIdAsync(line.BankStatementId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BankStatement), line.BankStatementId);
        var bank = await LedgerAccountOfAsync(statement, cancellationToken).ConfigureAwait(false);
        var credit = string.Equals(line.Direction, BankingVocabulary.Credit, StringComparison.Ordinal);
        var invoice = await repositories.Invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is not null)
        {
            RequireDirection(credit, "A debit cannot pay a customer invoice.");
            var amount = await payments.BookInvoiceAsync(line, invoice, handling, bank, cancellationToken).ConfigureAwait(false);
            line.MatchDocument(BankingVocabulary.InvoiceMatch, invoice.Id, amount, notes: null);
        }
        else
        {
            var passive = await repositories.PassiveInvoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(Invoice), invoiceId);
            RequireDirection(!credit, "A credit cannot pay a supplier invoice.");
            var amount = await payments.BookPassiveInvoiceAsync(line, passive, handling, bank, cancellationToken).ConfigureAwait(false);
            line.MatchDocument(BankingVocabulary.PassiveInvoiceMatch, passive.Id, amount, notes: null);
        }

        repositories.Lines.Update(line);
        await RefreshStatementAsync(statement, cancellationToken).ConfigureAwait(false);
        return line;
    }

    /// <summary>
    /// Files a line under a category by hand.
    /// </summary>
    /// <param name="lineId">The line.</param>
    /// <param name="category">The category.</param>
    /// <param name="ledgerAccountCode">The ledger account code, if any.</param>
    /// <param name="notes">The notes, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The categorised line.</returns>
    /// <exception cref="EntityNotFoundException">The line does not exist.</exception>
    /// <exception cref="RequestValidationException">The line is reconciled already.</exception>
    public async Task<BankStatementLine> CategorizeAsync(Guid lineId, string category, string? ledgerAccountCode, string? notes, CancellationToken cancellationToken)
    {
        var line = await RequireOpenLineAsync(lineId, cancellationToken).ConfigureAwait(false);
        var statement = await repositories.Statements.GetByIdAsync(line.BankStatementId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BankStatement), line.BankStatementId);
        var bank = await LedgerAccountOfAsync(statement, cancellationToken).ConfigureAwait(false);
        await FileUnderAsync(line, category, ledgerAccountCode, notes, ruleId: null, bank, cancellationToken).ConfigureAwait(false);
        await RefreshStatementAsync(statement, cancellationToken).ConfigureAwait(false);
        return line;
    }

    /// <summary>
    /// Undoes the reconciliation of a line: the payments it booked are removed, the entries reversed and the line is open again.
    /// </summary>
    /// <param name="lineId">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open line.</returns>
    /// <exception cref="EntityNotFoundException">The line does not exist.</exception>
    public async Task<BankStatementLine> UnmatchAsync(Guid lineId, CancellationToken cancellationToken)
    {
        var line = await repositories.Lines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BankStatementLine), lineId);
        if (!line.Reconciled)
        {
            return line;
        }

        if (BankingVocabulary.IsInvoiceMatch(line.ReconciliationType))
        {
            await payments.UndoAsync(line, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            await categories.UndoAsync(line, today, cancellationToken).ConfigureAwait(false);
        }

        line.Unmatch();
        repositories.Lines.Update(line);
        var statement = await repositories.Statements.GetByIdAsync(line.BankStatementId, cancellationToken).ConfigureAwait(false);
        if (statement is not null)
        {
            await RefreshStatementAsync(statement, cancellationToken).ConfigureAwait(false);
        }

        return line;
    }

    /// <summary>
    /// Derives the status of a statement from its repositories.Lines.
    /// </summary>
    /// <param name="statement">The tracked statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the status is set.</returns>
    public Task RefreshStatementAsync(BankStatement statement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statement);
        return RefreshCoreAsync(statement, cancellationToken);
    }

    private static void RequireDirection(bool allowed, string message)
    {
        if (!allowed)
        {
            throw RequestValidationException.ForField("invoice_id", message);
        }
    }

    private async Task RefreshCoreAsync(BankStatement statement, CancellationToken cancellationToken)
    {
        var stored = await repositories.Lines.ListAsync(l => l.BankStatementId == statement.Id, cancellationToken).ConfigureAwait(false);
        var reconciled = 0;
        foreach (var listed in stored)
        {
            // The list is read from the database, where the changes of this run are not saved yet: count the tracked instance.
            var line = await repositories.Lines.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false) ?? listed;
            reconciled += line.Reconciled ? 1 : 0;
        }

        statement.ApplyReconciliation(reconciled);
        repositories.Statements.Update(statement);
    }

    private async Task<bool> ReconcileLineAsync(BankStatementLine line, IReadOnlyList<BankReconciliationRule> activeRules, Guid? bank, CancellationToken cancellationToken)
    {
        var match = await matcher.FindAsync(line, cancellationToken).ConfigureAwait(false);
        if (match.IsMatch)
        {
            var id = match.DocumentId!.Value;
            var credit = string.Equals(match.DocumentType, BankingVocabulary.InvoiceMatch, StringComparison.Ordinal);
            var amount = credit
                ? await payments.BookInvoiceAsync(line, (await repositories.Invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))!, BankingVocabulary.DifferenceNone, bank, cancellationToken).ConfigureAwait(false)
                : await payments.BookPassiveInvoiceAsync(line, (await repositories.PassiveInvoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))!, BankingVocabulary.DifferenceNone, bank, cancellationToken).ConfigureAwait(false);
            line.MatchDocument(match.DocumentType!, id, amount, notes: null);
            repositories.Lines.Update(line);
            return true;
        }

        var rule = string.Equals(match.ExceptionCode, BankingVocabulary.Unmatched, StringComparison.Ordinal)
            ? activeRules.FirstOrDefault(r => r.Matches(line))
            : null;
        if (rule is not null)
        {
            await FileUnderAsync(line, rule.Category, rule.LedgerAccountCode, notes: null, rule.Id, bank, cancellationToken).ConfigureAwait(false);
            return true;
        }

        line.MarkException(match.ExceptionCode!, match.DocumentId);
        repositories.Lines.Update(line);
        return false;
    }

    private async Task FileUnderAsync(BankStatementLine line, string category, string? ledgerAccountCode, string? notes, Guid? ruleId, Guid? bank, CancellationToken cancellationToken)
    {
        line.Categorize(category, ledgerAccountCode, notes, ruleId);
        line.LinkJournalEntry(await categories.PostAsync(line, bank, cancellationToken).ConfigureAwait(false));
        repositories.Lines.Update(line);
    }

    private async Task<BankStatementLine> RequireOpenLineAsync(Guid lineId, CancellationToken cancellationToken)
    {
        var line = await repositories.Lines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BankStatementLine), lineId);
        return line.Reconciled ? throw RequestValidationException.ForField(LineField, "The line is already reconciled.") : line;
    }

    private async Task<Guid?> LedgerAccountOfAsync(BankStatement statement, CancellationToken cancellationToken) =>
        await bankAccounts.LedgerAccountOfAsync(statement.BankAccountId, cancellationToken).ConfigureAwait(false)
        ?? await bankAccounts.DefaultLedgerAccountAsync(cancellationToken).ConfigureAwait(false);
}
